using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class EdgeGrabber : MonoBehaviour
{
    [Header("設定項目")]
    public float detectDistance = 1.0f;
    public float climbDuration = 0.5f;
    public LayerMask climbableLayer;

    private bool _isClimbing = false;
    public bool IsClimbing => _isClimbing; // 外部から読み取り可能

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!_isClimbing && Input.GetKeyDown(KeyCode.E))
        {
            TryClimb();
        }
    }

    private void TryClimb()
    {
        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 forward = transform.forward;

        Debug.DrawRay(origin, forward * detectDistance, Color.red, 1f);

        if (Physics.Raycast(origin, forward, out RaycastHit wallHit, detectDistance, climbableLayer))
        {
            Debug.Log("壁を検出");

            Vector3 topCheckOrigin = wallHit.point + Vector3.up * 1.2f + forward * 0.3f;

            if (!Physics.Raycast(topCheckOrigin, Vector3.up, 1f))
            {
                Debug.Log("頭上にスペースあり");

                Vector3 downOrigin = wallHit.point + Vector3.up * 1.5f + forward * 0.5f;

                if (Physics.Raycast(downOrigin, Vector3.down, out RaycastHit floorHit, 2f, climbableLayer))
                {
                    Debug.Log("足場を検出");

                    StartCoroutine(ClimbTo(floorHit.point));
                }
            }
        }
    }

    private IEnumerator ClimbTo(Vector3 targetPoint)
    {
        _isClimbing = true;
        rb.isKinematic = true;

        Vector3 start = transform.position;
        Vector3 end = targetPoint + Vector3.up * 0.5f;

        float time = 0f;

        while (time < climbDuration)
        {
            float t = time / climbDuration;
            transform.position = Vector3.Lerp(start, end, t);
            time += Time.deltaTime;
            yield return null;
        }

        transform.position = end;
        rb.isKinematic = false;
        _isClimbing = false;
    }
}
