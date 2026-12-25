"""Live integration tests; requires running compose stack and NEXUS_ADMIN_KEY."""
import os, json, urllib.request, urllib.error, uuid, concurrent.futures
BASE=os.getenv("NEXUS_BASE_URL","http://127.0.0.1:8080")
KEY=os.environ["NEXUS_ADMIN_KEY"]
def call(method,path,data=None,authorized=True):
    headers={"Content-Type":"application/json"}
    if authorized: headers["X-Nexus-Admin-Key"]=KEY
    req=urllib.request.Request(BASE+path,data=None if data is None else json.dumps(data).encode(),headers=headers,method=method)
    try:
        with urllib.request.urlopen(req,timeout=10) as r:
            return r.status,json.loads(r.read() or b"null")
    except urllib.error.HTTPError as e:
        return e.code,None
assert call("GET","/health")[0]==200
assert call("GET","/api/config",authorized=False)[0]==200
player="/api/players/"+str(uuid.uuid4())+"/save"
assert call("GET",player,authorized=False)[0]==401
assert call("PUT",player,{"expectedRevision":0,"payload":{"level":1}})[0]==200
with concurrent.futures.ThreadPoolExecutor(max_workers=2) as pool:
    results=list(pool.map(lambda n:call("PUT",player,{"expectedRevision":1,"payload":{"level":n}})[0],[2,3]))
assert sorted(results)==[200,409],results
assert call("GET",player)[1]["revision"]==2
event={"id":str(uuid.uuid4()),"eventType":"mission_complete"}
assert call("POST","/api/telemetry",event)[1]["duplicate"] is False
assert call("POST","/api/telemetry",event)[1]["duplicate"] is True
print("PASS: health, public config, authorization, concurrent revision, telemetry idempotency")
