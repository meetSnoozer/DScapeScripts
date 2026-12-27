using UnityEngine;
using Photon.Pun;

public class queuePlatform : MonoBehaviourPun
{
    private MeshRenderer _mesh;
    private Collider _collider;
    private Renderer _rend;
    float timer=2.5f;
    float fade = 1f,alpha=1f;
    Color rendColor;
    
    void Awake() {
        _mesh = GetComponent<MeshRenderer>();
        _collider = GetComponent<Collider>();
        _rend = GetComponent<Renderer>();
        rendColor = _rend.material.color;
        if (transform.name == "black")
        {
            timer=3.25f;
           fade=1.3f;
        }
        if (transform.name == "black")
        {
            timer=4f;
           fade=1.6f;
        }
    }
    void Update()
    {
        timer-=Time.deltaTime;
        if (alpha > 0f)
        {
            alpha-=Time.deltaTime/fade;
            rendColor.a=alpha;
            _rend.material.color=rendColor;
        }
        if (timer <= 1f)
        {
            SetPlatformState(false);
            rendColor.a=0;
            _rend.material.color=rendColor;
        }
        if (timer <= 0f)
        {
            SetPlatformState(true);
            timer=2.5f;
            rendColor.a=1f;
            alpha=1f;
            fade=1f;
        }
    }
    //[PunRPC]
    public void SetPlatformState(bool visible) {
        if (this == null || _mesh == null) return;

        _mesh.enabled = visible;
        if (_collider != null) _collider.enabled = visible;
    }
}