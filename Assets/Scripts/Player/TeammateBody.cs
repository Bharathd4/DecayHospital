using UnityEngine;

// Lightweight third-person teammate silhouette; never rendered on its owner's camera.
public class TeammateBody : MonoBehaviour
{
    Transform leftLeg, rightLeg;
    Vector3 previous;
    float stride;
    Material uniform, dark, visor;
    public void Build(int colourIndex)
    {
        Color[] colours = {new Color(.18f,.40f,.45f),new Color(.45f,.38f,.18f),new Color(.32f,.38f,.24f),new Color(.39f,.26f,.40f)};
        uniform = Make(colours[colourIndex % 4]); dark = Make(new Color(.07f,.09f,.10f)); visor=Make(new Color(.24f,.55f,.62f));
        Part("Vest",PrimitiveType.Cube,new Vector3(0,1.15f,0),new Vector3(.46f,.58f,.27f),uniform);
        Part("Helmet",PrimitiveType.Sphere,new Vector3(0,1.66f,0),new Vector3(.34f,.36f,.34f),dark);
        Part("Visor",PrimitiveType.Cube,new Vector3(0,1.67f,.16f),new Vector3(.27f,.12f,.05f),visor);
        Part("Pack",PrimitiveType.Cube,new Vector3(0,1.2f,-.19f),new Vector3(.34f,.4f,.16f),dark);
        leftLeg=Part("Left leg",PrimitiveType.Capsule,new Vector3(-.13f,.44f,0),new Vector3(.20f,.40f,.22f),dark);
        rightLeg=Part("Right leg",PrimitiveType.Capsule,new Vector3(.13f,.44f,0),new Vector3(.20f,.40f,.22f),dark);
        Part("Left arm",PrimitiveType.Capsule,new Vector3(-.29f,1.12f,.1f),new Vector3(.17f,.29f,.18f),uniform).localRotation=Quaternion.Euler(-25,0,0);
        Part("Right arm",PrimitiveType.Capsule,new Vector3(.29f,1.12f,.1f),new Vector3(.17f,.29f,.18f),uniform).localRotation=Quaternion.Euler(-25,0,0);
        Part("Weapon",PrimitiveType.Cube,new Vector3(.23f,1.02f,.34f),new Vector3(.09f,.12f,.38f),dark);
        previous=transform.position;
    }
    Material Make(Color colour){var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=colour;return m;}
    Transform Part(string title,PrimitiveType shape,Vector3 position,Vector3 scale,Material material)
    {
        var obj=GameObject.CreatePrimitive(shape);obj.name=title;obj.transform.SetParent(transform,false);
        obj.transform.localPosition=position;obj.transform.localScale=scale;
        var collider=obj.GetComponent<Collider>();collider.enabled=false;Destroy(collider);
        obj.GetComponent<Renderer>().sharedMaterial=material;return obj.transform;
    }
    void LateUpdate()
    {
        if(leftLeg==null)return;
        float distance=Vector3.Distance(previous,transform.position);previous=transform.position;
        stride+=distance*8f;float angle=distance>.001f ? Mathf.Sin(stride)*22f : 0;
        leftLeg.localRotation=Quaternion.Euler(angle,0,0);rightLeg.localRotation=Quaternion.Euler(-angle,0,0);
        var health=GetComponentInParent<PlayerHealth>();
        transform.localRotation=health!=null && health.IsDead ? Quaternion.Euler(0,0,80) : Quaternion.identity;
    }
    void OnDestroy(){Destroy(uniform);Destroy(dark);Destroy(visor);}
}
