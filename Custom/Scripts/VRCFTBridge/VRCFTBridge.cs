using System;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace LocalFaceBridge {
public class VRCFTBridge : MVRScript {
    const int ListenPort = 9000, VrcftPort = 9001;
    Socket udp;
    byte[] buffer = new byte[65536];
    FaceOsc osc = new FaceOsc();
    JSONStorableString status;
    JSONStorableFloat gain, speed, gazeScale, tongueGain, tongueTravel, tongueLength, tongueJaw, tongueX, tongueY, bendGain, bendRest;
    bool hasCurl, hasTip;
    bool tongueDemo;
    int tongueCount;
    JSONStorableBool gaze, flipX, flipY, request, lids, mouth;
    float nextRequest, nextUI, last = -100, demoEnd, nextMap;
    bool asked, ready, demo, moving;
    string sex="female";
    string error = "", missing = "";
    GenerateDAZMorphsControlUI ui;
    EyesControl eyes;
    EyesControl.LookMode oldMode;
    FreeControllerV3 target, head;
    Vector3 oldPosition;
    class Link {
        public string key;
        public DAZMorph morph;
        public float scale, original, current;
        public bool owned, upper, tongue;
    }
    List<Link> links = new List<Link>();
    JSONStorableBool Toggle(string n, bool b) {
        JSONStorableBool t = new JSONStorableBool(n,b);
        RegisterBool(t); CreateToggle(t,true); return t;
    }
    JSONStorableFloat Slider(string n,float v,float min,float max) {
        JSONStorableFloat s = new JSONStorableFloat(n,v,min,max);
        RegisterFloat(s); CreateSlider(s); return s;
    }
    public override void Init() {
        if (containingAtom.type!="Person") { SuperController.LogError("Load VRCFTBridge on a Person"); return; }
        status = new JSONStorableString("Monitor","Starting...");
        CreateTextField(status).height=335;
        CreateButton("Test tongue - 6 seconds").button.onClick.AddListener(delegate { tongueDemo=true; demoEnd=Time.realtimeSinceStartup+6; });
        bendGain=Slider("Tip bend (+/-)",1.15f,-2,2);
        bendRest=Slider("Auto bend (0 = off)",-0.48f,-1,1);
        tongueGain=Slider("Tongue sensitivity",1.6f,0,4);
        tongueTravel=Slider("In-Out (reverse with minus)",1,-1,1);
        tongueLength=Slider("Extra tongue length",0.38f,0,1);
        tongueJaw=Slider("Open jaw for tongue",0.48f,0,1);
        tongueX=Slider("Tongue left-right",0.85f,-1,1);
        tongueY=Slider("Tongue up-down",0.65f,-1,1);
        gain=Slider("Expression gain",1,0,2);
        speed=Slider("Response",30,3,90);
        gazeScale=Slider("Gaze range",0.55f,0,1.5f);
        request=Toggle("Request VRCFT full output",true);
        lids=Toggle("Eyelids and brows",true);
        mouth=Toggle("Lower face",true);
        gaze=Toggle("Drive eye target",false);
        flipX=Toggle("Reverse gaze X",false);
        flipY=Toggle("Reverse gaze Y",false);
        CreateButton("Test face - 4 seconds",true).button.onClick.AddListener(delegate { tongueDemo=false; demoEnd=Time.realtimeSinceStartup+4; });
        CreateButton("Rescan morphs",true).button.onClick.AddListener(Map);
        CreateButton("Reconnect",true).button.onClick.AddListener(Connect);
        ready=true; Connect();
    }
    void Connect() {
        StopBridge();
        error=""; nextRequest=nextMap=nextUI=0;
        try {
            udp=new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp);
            udp.ReceiveBufferSize=524288;
            udp.Bind(new IPEndPoint(IPAddress.Loopback,ListenPort));
            udp.Blocking=false;
        } catch(Exception e) {
            if(udp!=null) udp.Close(); udp=null;
            error="Port "+ListenPort+" unavailable. Close VRChat or other receiver, then Reconnect. "+e.Message;
        }
    }
    void Ask(bool on) {
        if(udp==null)return;
        try {
            using(Socket s=new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp)) {
                s.SendTo(FaceOsc.Command(on),new IPEndPoint(IPAddress.Loopback,VrcftPort));
                asked=on;
            }
        } catch(SocketException e){error=e.Message;}
    }
    bool Add(string key,string names,float scale,bool upper) {
        DAZMorph m=null;
        foreach(string n in names.Split('|')) {
            try {m=ui.GetMorphByDisplayName(n);} catch(Exception){}
            if(m==null && !n.Contains(" ")) {
                try {m=ui.GetMorphByUid("Jackaroo.JarModularExpressions.2:/Custom/Atom/Person/Morphs/"+sex+"/Jackaroo/JaRExpressions1.2/"+n+".vmi");} catch(Exception){}
            }
            if(m!=null)break;
        }
        if(m==null){missing+=key+" ";return false;}
        Link l=new Link();l.key=key;l.tongue=key.StartsWith("Tongue");if(l.tongue)tongueCount++;l.morph=m;l.scale=scale;l.upper=upper;links.Add(l);return true;
    }
    void Map() {
        Release(); links.Clear(); missing=""; tongueCount=0; hasCurl=false; hasTip=false;
        nextMap=Time.realtimeSinceStartup+2;
        DAZCharacterSelector geo=containingAtom.GetStorableByID("geometry") as DAZCharacterSelector;
        ui=geo==null?null:geo.morphsControlUI;
        if(ui==null)return;
        sex=geo.gender.ToString().ToLowerInvariant()=="male"?"male":"female";
        head=containingAtom.GetStorableByID("headControl") as FreeControllerV3;
        target=containingAtom.GetStorableByID("eyeTargetControl") as FreeControllerV3;
        eyes=containingAtom.GetStorableByID("Eyes") as EyesControl;
        Add("JawOpen","Mouth Open Wide|Mouth Open",0.85f,false);
        Add("BrowInnerUp","BrowU_C|Brow Inner Up",0.8f,true);
        Add("LipPucker","LipsPucker|Lips Pucker|Mouth Pucker",0.85f,false);
        Add("LipFunnel","LipsFunnel|Lips Funnel",0.6f,false);
        Add("CheekPuff","Puff|Cheeks Balloon",0.8f,false);
        Add("TongueOut","Tongue In-Out|Tongue In Out",1,false);
        Add("TongueLength","Tongue Length",1,false);
        Add("TongueX","Tongue Side-Side|Tongue Side to Side",1,false);
        Add("TongueY","Tongue Raise-Lower|Tongue Raise Lower",1,false);
        Add("TongueRoll","Tongue Roll 2|Tongue Roll 1|Tongue Roll",0.65f,false);
        hasCurl=Add("TongueCurl","Tongue Curl",1,false);
        hasTip=Add("TongueTip","Tongue Up-Down",1,false);
        Add("JawForward","JawForward",0.45f,false);
        foreach(string side in new string[]{"Left","Right"}) {
            string s="_"+side.Substring(0,1);
            Add("EyeClosed"+side,"Eyes Closed "+side,1,true);
            Add("EyeSquint"+side,"EyeSquint"+s,0.5f,true);
            Add("BrowDown"+side,"BrowD"+s,0.75f,true);
            Add("BrowOuterUp"+side,"BrowU"+s,0.8f,true);
            Add("MouthSmile"+side,"MouthSmile"+s+"|Mouth Smile "+side,0.85f,false);
            Add("MouthFrown"+side,"MouthFrown"+s+"|Mouth Frown "+side,0.7f,false);
            Add("Jaw"+side,"Jaw"+side,0.55f,false);
            Add("MouthUpperUp"+side,"LipUpperUp"+s,0.55f,false);
            Add("MouthLowerDown"+side,"LipLowerDown"+s,0.55f,false);
            Add("MouthPress"+side,"MouthPress"+s,0.45f,false);
            Add("NoseSneer"+side,"Sneer"+s,0.55f,false);
            Add("CheekSquint"+side,"CheekSquint"+s,0.45f,false);
        }
        if(missing!="")SuperController.LogMessage("VRCFT skipped: "+missing);
    }
    void Restore(Link l) {
        if(!l.owned)return;
        l.owned=false;
        if(Mathf.Abs(l.morph.morphValue-l.current)<0.001f)l.morph.morphValue=l.original;
    }
    void ReleaseEyes(){
        if(!moving)return;
        moving=false;
        if(eyes!=null && eyes.currentLookMode==EyesControl.LookMode.Target)eyes.currentLookMode=oldMode;
        if(target!=null)target.control.position=oldPosition;
    }
    void Release(){foreach(Link l in links)Restore(l);ReleaseEyes();}
    void StopBridge(){
        if(asked)Ask(false);
        if(udp!=null)udp.Close();
        udp=null; osc.values.Clear(); last=-100; demoEnd=0; Release();
    }
    void OnDisable(){StopBridge();}
    void OnDestroy(){StopBridge();}
    void OnEnable(){if(ready && udp==null)Connect();}
    string ShowChannel(string key){
        return osc.values.ContainsKey(key)?osc.Get(key).ToString("F2"):"--";
    }
    void Update(){
        if(!ready)return;
        float now=Time.realtimeSinceStartup;
        if(now>=nextMap && links.Count==0)Map();
        if(udp!=null){
            if(asked && !request.val)Ask(false);
            if(request.val && now>=nextRequest && (!asked || now-last>2)){Ask(true);nextRequest=now+2;}
            try{
                for(int i=0;i<96 && udp.Available>0;i++){
                    int n=udp.Receive(buffer);
                    if(osc.Read(buffer,0,n,0))last=now;
                }
            }catch(SocketException e){if(e.SocketErrorCode!=SocketError.WouldBlock)error=e.Message;}
        }
        demo=demoEnd>now;
        bool live=now-last<2;
        if(!live && osc.values.Count>0)osc.values.Clear();
        bool test=demo && tongueDemo;
        float t=6-(demoEnd-now);
        float extension=test?Mathf.Clamp01(Mathf.Min(t,6-t)*2):demo?0:Mathf.Clamp01(osc.Get("TongueOut")*tongueGain.val);
        float tx=test?0:osc.Axis("TongueX","TongueRight","TongueLeft");
        float ty=test?0:osc.Axis("TongueY","TongueUp","TongueDown");
        float arch=test?(t<1 || t>5?0:(t<3?0.85f:-0.85f)):osc.Arch();
        float bend=FaceOsc.Bend(arch,ty,extension,bendGain.val,test?0:bendRest.val);
        if(now>=nextUI){
            nextUI=now+0.35f;
            status.val="VRCFT Bridge 1.2   /   UDP "+ListenPort+"\n"+
                (demo?"TEST":live?"LIVE":"Waiting for v2 floats")+"   |   "+osc.values.Count+" channels\n"+
                links.Count+" / 37 morphs   |   Gaze "+(eyes!=null && target!=null && head!=null?"ready":"unavailable")+
                "\nJaw "+osc.Get("JawOpen").ToString("F2")+"   Blink L "+osc.Get("EyeClosedLeft").ToString("F2")+
                "\nTongue "+tongueCount+"/7   Out "+ShowChannel("TongueOut")+"   X "+tx.ToString("F2")+"   Y "+ty.ToString("F2")+
                "\nCurl "+(hasCurl?"OK":"--")+"  Tip "+(hasTip?"OK":"--")+"  Arch "+arch.ToString("F2")+"  Bend "+bend.ToString("F2")+
                "\n"+error+(missing==""?"":"\nMissing: "+missing.Substring(0,Math.Min(65,missing.Length)));
        }
        if(!demo && !live){Release();return;}
        float blend=1-Mathf.Exp(-speed.val*Time.unscaledDeltaTime);
        foreach(Link l in links){
            float v;
            if(!(l.upper?lids.val:mouth.val)){Restore(l);continue;}
            if(l.tongue){
                if(!test && (demo || !osc.HasTongue())){Restore(l);continue;}
                if(l.key=="TongueOut")v=extension*tongueTravel.val;
                else if(l.key=="TongueLength")v=extension*tongueLength.val;
                else if(l.key=="TongueX")v=tx*tongueX.val;
                else if(l.key=="TongueY")v=ty*tongueY.val;
                else if(l.key=="TongueCurl")v=bend;
                else if(l.key=="TongueTip")v=bend*(hasCurl?0.42f:1f);
                else v=test?0:Mathf.Clamp01(osc.Get("TongueRoll"));
            }else if(test){
                if(l.key!="JawOpen"){Restore(l);continue;}
                v=0.72f*extension;
            }else if(l.key=="JawOpen" && !demo && extension>0){
                v=Mathf.Max(osc.Get("JawOpen"),extension*tongueJaw.val);
            }else if(demo){
                v=0;
                if(demoEnd-now>2 && l.key=="JawOpen")v=0.65f;
                if(demoEnd-now<=2 && l.key.StartsWith("MouthSmile"))v=0.9f;
                if(demoEnd-now<1 && l.key=="EyeClosedLeft")v=1;
            }else if(l.key=="CheekPuff"){
                if(!osc.values.ContainsKey("CheekPuffLeft")&&!osc.values.ContainsKey("CheekPuffRight")){Restore(l);continue;}
                v=Mathf.Max(osc.Get("CheekPuffLeft"),osc.Get("CheekPuffRight"));
            }else if(!osc.values.TryGetValue(l.key,out v)){Restore(l);continue;}
            if(!l.owned){l.current=l.original=l.morph.morphValue;l.owned=true;}
            float delta=l.tongue?v*l.scale:Mathf.Max(0,v)*l.scale*gain.val;
            float low=l.tongue && (l.key=="TongueOut" || l.key=="TongueX" || l.key=="TongueY" || l.key=="TongueCurl" || l.key=="TongueTip")?-1f:0;
            l.current=Mathf.Lerp(l.current,Mathf.Clamp(l.original+delta,Mathf.Min(l.original,low),Mathf.Max(l.original,1)),blend);
            l.morph.morphValue=l.current;
        }
        if(!test && gaze.val && head!=null && eyes!=null && target!=null && (demo || osc.values.ContainsKey("EyeX") || osc.values.ContainsKey("EyeY"))){
            if(!moving){oldMode=eyes.currentLookMode;oldPosition=target.control.position;moving=true;}
            eyes.currentLookMode=EyesControl.LookMode.Target;
            float x=demo?Mathf.Sin(now*3):osc.Get("EyeX"), y=demo?0:osc.Get("EyeY");
            target.control.position=head.control.position+head.control.rotation*new Vector3(x*gazeScale.val*(flipX.val?-1:1),0.05f+y*gazeScale.val*(flipY.val?-1:1),1);
        }else ReleaseEyes();
    }
}

public class FaceOsc {
    public Dictionary<string,float> values=new Dictionary<string,float>();
    const string prefix="/avatar/parameters/v2/";
    byte[] tmp=new byte[4];
    public float Get(string key){float f;return values.TryGetValue(key,out f)?f:0;}
    public bool HasTongue(){
        return values.ContainsKey("TongueOut") || values.ContainsKey("TongueX") || values.ContainsKey("TongueY") ||
            values.ContainsKey("TongueLeft") || values.ContainsKey("TongueRight") || values.ContainsKey("TongueUp") ||
            values.ContainsKey("TongueDown") || values.ContainsKey("TongueRoll") ||
            values.ContainsKey("TongueArchY") || values.ContainsKey("TongueCurlUp") || values.ContainsKey("TongueBendDown");
    }
    public float Arch(){
        if(values.ContainsKey("TongueArchY"))return Get("TongueArchY");
        return Get("TongueCurlUp")-Get("TongueBendDown");
    }
    public static float Bend(float arch,float y,float extension,float gain,float rest){
        // Fade out the simulated bend as a measured arch takes over.
        float fallback=rest==0f?0f:extension*(rest+0.85f*y);
        float weight=Math.Max(0f,1f-Math.Abs(arch)*5f);
        return Math.Max(-1f,Math.Min(1f,gain*(arch+weight*fallback)));
    }
    public float Axis(string axis,string positive,string negative){
        if(values.ContainsKey(positive) || values.ContainsKey(negative))return Get(positive)-Get(negative);
        return Get(axis);
    }
    public static byte[] Command(bool on){
        return Encoding.ASCII.GetBytes("/vrcft/settings/forceRelevant\0\0\0,"+(on?"T":"F")+"\0\0");
    }
    int Int(byte[] b,int p){return (b[p]<<24)|(b[p+1]<<16)|(b[p+2]<<8)|b[p+3];}
    public bool Read(byte[] b,int p,int end,int depth){
        if(depth>5 || end-p<8)return false;
        if(b[p]==35){
            if(end-p<16 || Int(b,p)!=0x2362756e || Int(b,p+4)!=0x646c6500)return false;
            bool ok=false;
            p+=16;
            while(p<=end-4){
                int n=Int(b,p);p+=4;
                if(n<=0 || n>end-p || (n&3)!=0)break;
                ok=Read(b,p,p+n,depth+1)||ok;p+=n;
            }
            return ok;
        }
        if(end-p<prefix.Length+9 || end-p>160)return false;
        for(int i=0;i<prefix.Length;i++)if(b[p+i]!=prefix[i])return false;
        int start=p+prefix.Length,q=start;
        while(q<end && b[q]!=0)q++;
        int tag=(q+4)&~3;
        // forceRelevant can send a bool and a float at the same address.
        if(q==start || tag!=end-8 || Int(b,tag)!=0x2c660000)return false;
        for(int i=0;i<4;i++)tmp[BitConverter.IsLittleEndian?3-i:i]=b[tag+4+i];
        float f=BitConverter.ToSingle(tmp,0);
        if(float.IsNaN(f)||float.IsInfinity(f))return false;
        string key=Encoding.ASCII.GetString(b,start,q-start);
        values[key]=Math.Max(-1f,Math.Min(1f,f));return true;
    }
}
}





