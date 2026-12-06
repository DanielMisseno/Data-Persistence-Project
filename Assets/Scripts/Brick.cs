using UnityEngine;
using UnityEngine.Events;

public class Brick : MonoBehaviour
{
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    public int pointValue;

    public UnityEvent<int> onDestroyed;

    private void Start()
    {
        var renderer = GetComponentInChildren<Renderer>();
        var block = new MaterialPropertyBlock();

        switch (pointValue)
        {
            case 1 :
                block.SetColor(BaseColor, Color.green);
                break;
            case 2:
                block.SetColor(BaseColor, Color.yellow);
                break;
            case 5:
                block.SetColor(BaseColor, Color.blue);
                break;
            default:
                block.SetColor(BaseColor, Color.red);
                break;
        }
        renderer.SetPropertyBlock(block);
    }

    private void OnCollisionEnter()
    {
        onDestroyed.Invoke(pointValue);

        // slight delay to be sure the ball have time to bounce
        Destroy(gameObject, 0.2f);
    }
}
