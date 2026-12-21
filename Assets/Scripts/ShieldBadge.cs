using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public sealed class ShieldBadge : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Vector2[] outline={new Vector2(-.4f,.36f),new Vector2(0f,.48f),new Vector2(.4f,.36f),
            new Vector2(.34f,-.15f),new Vector2(0f,-.48f),new Vector2(-.34f,-.15f)};
        Layer(mesh,outline,1f,new Color(1f,.7f,.15f));
        Layer(mesh,outline,.8f,new Color(.08f,.4f,.58f));
        Vector2[] gem={new Vector2(0f,.23f),new Vector2(.14f,0f),new Vector2(0f,-.23f),new Vector2(-.14f,0f)};
        Layer(mesh,gem,1f,new Color(.4f,1f,.92f));
    }
    private void Layer(VertexHelper mesh,Vector2[] points,float scale,Color shade)
    {
        int start=mesh.currentVertCount;
        Rect rect=rectTransform.rect;
        mesh.AddVert(rect.center,shade,Vector2.zero);
        foreach(Vector2 point in points) mesh.AddVert(rect.center+Vector2.Scale(point*scale,rect.size),shade,Vector2.zero);
        for(int i=0;i<points.Length;i++) mesh.AddTriangle(start,start+1+i,start+1+(i+1)%points.Length);
    }
}
