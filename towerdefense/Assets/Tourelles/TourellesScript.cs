using UnityEngine;

public class TourellesScript : MonoBehaviour
{
    [SerializeField]
    private Transform canonTransform;
    private RaycastHit hitInfo;
    [SerializeField]
    private LayerMask rayCastLayer;

    private Vector3 pointHitRaycast;

    [SerializeField]
    private Transform viseur;
    [SerializeField]
    private GameObject bulletEnnemiPrefab;
    [SerializeField]
    private GameObject bulletOtagePrefab;


    [SerializeField]
    private float pvMax;
    private float pv;
    public void AddPv(float _pv)
    {
        pv = pv + _pv;
    }

    public float GetFillAmountPvRapport()
    {
        return pv / pvMax;
    }



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pv = pvMax;
    }

    // Update is called once per frame
    void Update()
    {
        TireRaycastCamToSol();
        DetermineCanonRotation();
        TirMunition(0, bulletEnnemiPrefab);
        TirMunition(1, bulletOtagePrefab);
    }



    public void TireRaycastCamToSol()
    {
        GameObject maCam = GameObject.Find("Main Camera");
        if(maCam == null)
        {
            Debug.Log("Main Camera not found");
            return;
        }

        Camera cam = maCam.GetComponent<Camera>();
        if(cam == null)
        {
            Debug.Log("Camera component not found");
            return;
        }

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray,out hitInfo, Mathf.Infinity, rayCastLayer))
        {
            pointHitRaycast = hitInfo.point;
        }
    }

    public void DetermineCanonRotation()
    {
        Vector3 dirToLook = pointHitRaycast - transform.position;
        dirToLook.z = 0f;
        canonTransform.rotation = Quaternion.LookRotation(dirToLook);
    }


    public void TirMunition(int _clic, GameObject _prefab)
    {
        if(Input.GetMouseButtonDown(_clic))
        {
            GameObject myBullet = Instantiate(_prefab);
            myBullet.transform.position = viseur.position;
            myBullet.transform.rotation = viseur.rotation;
        }
    }

}
