import subprocess,os,urllib.request,urllib.error,time,json,shutil,tempfile,datetime
from pathlib import Path
root=Path(__file__).resolve().parents[1]/'src'/'CourtConnect.Web'
dotnet=shutil.which('dotnet')
if not dotnet: raise SystemExit('Install .NET 10 SDK and add dotnet to PATH first.')
class NoRedirect(urllib.request.HTTPRedirectHandler):
 def redirect_request(self,*a,**k): return None
opener=urllib.request.build_opener(NoRedirect())
def get(path):
 try:
  r=opener.open('http://127.0.0.1:5149'+path,timeout=5)
 except urllib.error.HTTPError as e:r=e
 return r.status,dict(r.headers),r.read().decode()
results=[]
for env in ['Development','Production']:
 log=open(Path(tempfile.gettempdir())/('cc-'+env+'.log'),'w')
 proc=subprocess.Popen([dotnet,'bin/Debug/net10.0/CourtConnect.Web.dll','--urls','http://127.0.0.1:5149'],cwd=root,env={**os.environ,'ASPNETCORE_ENVIRONMENT':env},stdout=log,stderr=log)
 try:
  for i in range(40):
   try:get('/');break
   except urllib.error.URLError:time.sleep(.2)
  if env=='Development':
   for path in ['/','/Facilities','/Facilities/Details/1','/Calendar','/Workspace','/Workspace/Module/A','/Workspace/Module/B','/Workspace/Module/C','/Workspace/Module/D','/Account/Login','/Account/Register']:
    s,h,b=get(path);assert s==200,(path,s,b[:200]);assert '<h1' in b;results.append(path+' 200')
   s,h,b=get('/Facilities?q=Badminton');assert b.count('class="facility-card"')==2
   s,h,b=get('/Facilities?q=zzzz');assert 'No facilities found' in b
   s,h,b=get('/Facilities?sport=Tennis');assert b.count('class="facility-card"')==1
   assert get('/Facilities/Details/999')[0]==404
   assert get('/Workspace/Module')[0]==404
   today=datetime.datetime.now(datetime.timezone(datetime.timedelta(hours=8))).date().isoformat()
   s,h,b=get('/Calendar/Slots?facilityId=1&date='+today)
   data=json.loads(b);assert s==200 and data['preview'] and len(data['slots'])==14
   assert all(not slot['available'] for slot in data['slots'])
   assert get('/Calendar/Slots?facilityId=1&date=bad')[0]==400
   assert get('/Calendar/Slots?facilityId=999&date='+today)[0]==404
   results.append('Calendar JSON: 14 disabled preview slots; invalid date and missing court rejected')
   for path in ['/Bookings','/Bookings/Create?slotId=1','/AdminBookings','/Payments','/Profile','/Admin']:
    s,h,b=get(path);assert s==302 and '/Account/Login' in h.get('Location',''),(path,s,h);results.append(path+' requires login')
   results.append('Search, sport filter, empty state and missing IDs passed')
  else:
   assert get('/')[0]==200
   assert 'TEAM DEVELOPMENT' not in get('/')[2]
   assert get('/Workspace')[0]==404
   assert get('/Workspace/Module/C')[0]==404
   results.append('Production workspace hidden; preview banner absent')
 finally:
  proc.terminate();proc.wait(timeout=10);log.close()
print(json.dumps(results,indent=2))

