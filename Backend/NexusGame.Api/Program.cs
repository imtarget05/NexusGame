using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Npgsql;

var builder=WebApplication.CreateBuilder(args);
var db=builder.Configuration.GetConnectionString("Nexus") ?? throw new InvalidOperationException("ConnectionStrings:Nexus required");
var admin=builder.Configuration["Nexus:AdminKey"] ?? throw new InvalidOperationException("Nexus:AdminKey required");
if(admin.Length<32)throw new InvalidOperationException("Admin key must contain at least 32 characters");
builder.Services.AddSingleton(NpgsqlDataSource.Create(db));
builder.Services.AddRateLimiter(options=>options.AddFixedWindowLimiter("api",o=>{o.PermitLimit=60;o.Window=TimeSpan.FromMinutes(1);o.QueueLimit=0;}));
builder.WebHost.ConfigureKestrel(o=>o.Limits.MaxRequestBodySize=16*1024);
var app=builder.Build();
app.UseRateLimiter();
var source=app.Services.GetRequiredService<NpgsqlDataSource>();
await using(var command=source.CreateCommand("""
CREATE TABLE IF NOT EXISTS player_save (
 player_id uuid PRIMARY KEY, revision bigint NOT NULL CHECK (revision>0),
 payload jsonb NOT NULL, updated_at timestamptz NOT NULL DEFAULT now()
);
CREATE TABLE IF NOT EXISTS telemetry (
 id uuid PRIMARY KEY, event_type text NOT NULL CHECK (event_type IN ('session_start','session_end','mission_complete')),
 created_at timestamptz NOT NULL DEFAULT now()
);
""")) { await command.ExecuteNonQueryAsync(); }
bool Authorized(HttpRequest r)
{
    var supplied=r.Headers["X-Nexus-Admin-Key"].ToString();
    return CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(supplied)),SHA256.HashData(Encoding.UTF8.GetBytes(admin)));
}
app.MapGet("/health",async (CancellationToken ct)=>{
    try { await using var c=source.CreateCommand("SELECT 1"); await c.ExecuteScalarAsync(ct);return Results.Ok(new{status="healthy"}); }
    catch(NpgsqlException){return Results.StatusCode(503);}
});
app.MapGet("/api/config",()=>Results.Ok(new{version=1,telemetryEnabled=false})).RequireRateLimiting("api");
app.MapPost("/api/telemetry",async (TelemetryInput input,HttpRequest request,CancellationToken ct)=>{
    if(!Authorized(request))return Results.Unauthorized();
    if(input.Id==Guid.Empty||input.EventType is not ("session_start" or "session_end" or "mission_complete"))return Results.BadRequest();
    await using var command=source.CreateCommand("INSERT INTO telemetry(id,event_type) VALUES($1,$2) ON CONFLICT(id) DO NOTHING");
    command.Parameters.AddWithValue(input.Id);command.Parameters.AddWithValue(input.EventType);
    var changed=await command.ExecuteNonQueryAsync(ct);
    return Results.Ok(new{accepted=true,duplicate=changed==0});
}).RequireRateLimiting("api");
app.MapGet("/api/players/{id:guid}/save",async (Guid id,HttpRequest request,CancellationToken ct)=>{
    if(!Authorized(request))return Results.Unauthorized();
    await using var command=source.CreateCommand("SELECT revision,payload::text FROM player_save WHERE player_id=$1");
    command.Parameters.AddWithValue(id);await using var reader=await command.ExecuteReaderAsync(ct);
    if(!await reader.ReadAsync(ct))return Results.NotFound();
    using var doc=JsonDocument.Parse(reader.GetString(1));
    return Results.Ok(new{revision=reader.GetInt64(0),payload=doc.RootElement.Clone()});
}).RequireRateLimiting("api");
app.MapPut("/api/players/{id:guid}/save",async (Guid id,SaveInput input,HttpRequest request,CancellationToken ct)=>{
    if(!Authorized(request))return Results.Unauthorized();
    if(id==Guid.Empty||input.ExpectedRevision<0||input.ExpectedRevision==long.MaxValue||input.Payload.ValueKind!=JsonValueKind.Object)return Results.BadRequest();
    // First write requires revision 0; later writes are compare-and-swap updates.
    var sql=input.ExpectedRevision==0
        ?"INSERT INTO player_save(player_id,revision,payload) VALUES($1,1,$2::jsonb) ON CONFLICT(player_id) DO NOTHING RETURNING revision"
        :"UPDATE player_save SET revision=revision+1,payload=$2::jsonb,updated_at=now() WHERE player_id=$1 AND revision=$3 RETURNING revision";
    await using var command=source.CreateCommand(sql);
    command.Parameters.AddWithValue(id);command.Parameters.AddWithValue(input.Payload.GetRawText());
    if(input.ExpectedRevision!=0)command.Parameters.AddWithValue(input.ExpectedRevision);
    var next=await command.ExecuteScalarAsync(ct);
    return next==null?Results.Conflict(new{error="stale_revision"}):Results.Ok(new{revision=(long)next});
}).RequireRateLimiting("api");
app.Run();
record TelemetryInput(Guid Id,string EventType);
record SaveInput(long ExpectedRevision,JsonElement Payload);
