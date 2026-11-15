using UnityEngine;
using UnityEngine.UI;
// Lightweight vector symbols: no font glyph dependency or texture downloads.
public sealed class TouchControlIcon : MaskableGraphic
{
    public string symbol;
    void Line(VertexHelper v,Vector2 a,Vector2 b,float width=2.5f)
    {
        Vector2 n=new Vector2(-(b-a).y,(b-a).x).normalized*width*.5f;
        int i=v.currentVertCount;v.AddVert(a-n,color,Vector2.zero);v.AddVert(a+n,color,Vector2.zero);v.AddVert(b+n,color,Vector2.zero);v.AddVert(b-n,color,Vector2.zero);v.AddTriangle(i,i+1,i+2);v.AddTriangle(i,i+2,i+3);
    }
    void L(VertexHelper v,float x,float y,float a,float b){Line(v,new Vector2(x,y),new Vector2(a,b));}
    void Circle(VertexHelper v,float r,float start=0,float end=360){for(float a=start;a<end;a+=12){float b=Mathf.Min(a+12,end);Line(v,new Vector2(Mathf.Cos(a*Mathf.Deg2Rad),Mathf.Sin(a*Mathf.Deg2Rad))*r,new Vector2(Mathf.Cos(b*Mathf.Deg2Rad),Mathf.Sin(b*Mathf.Deg2Rad))*r);}}
    protected override void OnPopulateMesh(VertexHelper v)
    {
        v.Clear();
        if(symbol=="JUMP"){L(v,0,-20,0,20);L(v,-14,6,0,20);L(v,14,6,0,20);L(v,-17,-22,17,-22);}
        else if(symbol=="SWITCH"){L(v,-22,9,22,9);L(v,22,9,11,20);L(v,-22,-9,22,-9);L(v,-22,-9,-11,-20);}
        else if(symbol=="RELOAD"){Circle(v,21,40,330);L(v,18,-11,25,-1);L(v,18,-11,8,-7);}
        else if(symbol=="INSPECT"){Circle(v,15);L(v,11,-11,25,-25);}
        else if(symbol=="LOOK SPEED"){for(int i=-1;i<=1;i++){float x=i*16;L(v,x,-22,x,22);float y=i==0?10:-7;L(v,x-6,y,x+6,y);}}
        else {Circle(v,symbol=="RING"?60:symbol=="KNOB"?22:19);if(symbol=="FIRE"||symbol=="SCOPE"){L(v,-28,0,-10,0);L(v,10,0,28,0);L(v,0,-28,0,-10);L(v,0,10,0,28);if(symbol=="FIRE")Circle(v,5);}}
    }
}
