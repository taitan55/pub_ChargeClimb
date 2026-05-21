using UnityEngine;
using UnityEngine.InputSystem;

//先輩のコードをゲームに合わせて変更した

public class TPSCamera : MonoBehaviour
{

    public Transform target;
    public Vector3 offset = new Vector3(0, 2, -4);
    public float sensitivity = 3f;
    public float smoothTime = 0.05f;
    public float cameraCollisionRadius = 0.2f;
    public LayerMask collisionMask;

    private float yaw = 0f;
    private float pitch = 10f;
    private Vector3 currentVelocity;
    private Vector3 smoothedLookTarget;

    // カメラ固定用
    private bool isCameraLocked = false;
    private Vector3 lockedCameraPosition;
    private Quaternion lockedCameraRotation;

    [SerializeField] private GameObject lockUI;

    [SerializeField] private SEHub SEHub;
    [SerializeField] OptionToggle opToggle;


    PlayerAction controls;
    private void Awake()
    {
        if (target)
        {
            smoothedLookTarget = target.position + Vector3.up * 1.2f;
        }

        controls = new PlayerAction();
    }
  

    private Vector2 lookInput;



    public void CamLockTap()
    {
        // 「Player」アクションの「Move」アクションマップを有効
        controls.Player.LockCamera.Enable();

        // 入力時に呼ばれるイベントを登録

        controls.Player.LockCamera.canceled += OnLockCamera;   // 離した時
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void OnLockCamera(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (opToggle.blPause) return;

        SEHub.CamLock(); // サウンド再生

        isCameraLocked = !isCameraLocked;

        if (isCameraLocked)
        {
            lockUI.SetActive(true);
            lockedCameraPosition = transform.position;
            lockedCameraRotation = transform.rotation;
        }
        else
        {
            lockUI.SetActive(false);
        }
    }

    void LateUpdate()
    {
        if (!target) return;
        if (opToggle.blPause) return;
        if(isCameraLocked) return;
      

        // ここをマウス軸入力からlookInputに置き換え
        yaw += lookInput.x * sensitivity*2f;
        pitch -= lookInput.y * sensitivity*2f;
        pitch = Mathf.Clamp(pitch, -30f, 60f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredCameraPos = target.position + rotation * offset;

        Vector3 direction = (desiredCameraPos - target.position).normalized;
        float desiredDistance = offset.magnitude;

        if (Physics.SphereCast(target.position, cameraCollisionRadius, direction, out RaycastHit hit, desiredDistance, collisionMask))
        {
            float adjustedDistance = Mathf.Max(0.1f, hit.distance - cameraCollisionRadius - 0.1f); // ← プレイヤー側にさらに0.1m寄せる
            desiredCameraPos = target.position + direction * adjustedDistance;

        }

        //地面にめり込まないようにする
        // desiredCameraPos を決定した後に補正する
        float minHeight = target.position.y + 0.3f; // プレイヤーの足元より0.5m上
        if (desiredCameraPos.y < minHeight)
        {
            desiredCameraPos.y = minHeight;
        }

        transform.position = Vector3.SmoothDamp(transform.position, desiredCameraPos, ref currentVelocity, smoothTime);

        Vector3 targetLookPoint = target.position + Vector3.up * 1.2f;
        smoothedLookTarget = Vector3.Lerp(smoothedLookTarget, targetLookPoint, Time.deltaTime * 10f);

        Quaternion targetRotation = Quaternion.LookRotation(smoothedLookTarget - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    }



    //public Transform target;               // プレイヤー
    //public Vector3 offset = new Vector3(0, 2, -4);  // カメラの相対位置
    //public float sensitivity = 3f;         // 回転感度
    //public float smoothTime = 0.05f;       // なめらか追従時間
    //public float cameraCollisionRadius = 0.2f; // カメラの半径（めり込み防止用）
    //public LayerMask collisionMask;        // 壁や障害物に使うレイヤー

    //private float yaw = 0f;
    //public float Yaw => yaw;
    //private float pitch = 10f;
    //private Vector3 currentVelocity;

    //    void LateUpdate()
    //    {
    //        if (!target) return;

    //        // 回転入力（マウスまたは右スティック）
    //        yaw += Input.GetAxis("Mouse X") * sensitivity;
    //        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
    //        pitch = Mathf.Clamp(pitch, -30f, 60f);

    //        // 回転をもとにカメラの理想位置を計算
    //        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
    //        Vector3 desiredCameraPos = target.position + rotation * offset;

    //        // プレイヤーからカメラの理想位置への方向
    //        Vector3 direction = (desiredCameraPos - target.position).normalized;
    //        float desiredDistance = offset.magnitude;


    //        // Raycastで障害物を検出
    //        if (Physics.SphereCast(target.position, cameraCollisionRadius, direction, out RaycastHit hit, desiredDistance, collisionMask))
    //        {
    //            // 障害物があるので、その手前にカメラを配置
    //            desiredCameraPos = target.position + direction * (hit.distance - cameraCollisionRadius);
    //        }

    //        // なめらかにカメラ移動
    //        transform.position = Vector3.SmoothDamp(transform.position, desiredCameraPos, ref currentVelocity, smoothTime);
    //        transform.LookAt(target.position + Vector3.up * 1.5f); // 胸あたりを見る
    //    }
    //}

    //if (Input.GetMouseButtonDown(1))
    //{
    //    SEHub.CamLock();

    //    isCameraLocked = !isCameraLocked;

    //    if (isCameraLocked)
    //    {
    //        lockUI.SetActive(true);
    //        lockedCameraPosition = transform.position;
    //        lockedCameraRotation = transform.rotation;
    //    }
    //    else
    //    {
    //        lockUI.SetActive(false);
    //    }
    //}

    //if (isCameraLocked)
    //{
    //    transform.position = lockedCameraPosition;
    //    transform.rotation = lockedCameraRotation;
    //    return;
    //}

    //void LateUpdate()
    //{
    //    if (!target) return;
    //    if (opToggle.blPause) { return; }//ポーズ中なら処理を無効化
    //    // 右クリックで固定/解除
    //    if (Input.GetMouseButtonDown(1))
    //    {
    //        SEHub.CamLock();

    //        isCameraLocked = !isCameraLocked;

    //        if (isCameraLocked)
    //        {
    //            lockUI.SetActive(true);
    //            lockedCameraPosition = transform.position;
    //            lockedCameraRotation = transform.rotation;
    //        }
    //        else
    //        {
    //            lockUI.SetActive(false);
    //        }
    //    }

    //    if (isCameraLocked)
    //    {
    //        transform.position = lockedCameraPosition;
    //        transform.rotation = lockedCameraRotation;
    //        return;
    //    }

    //    // カメラ回転入力
    //    yaw += Input.GetAxis("Mouse X") * sensitivity;
    //    pitch -= Input.GetAxis("Mouse Y") * sensitivity;
    //    pitch = Mathf.Clamp(pitch, -30f, 60f);

    //    Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
    //    Vector3 desiredCameraPos = target.position + rotation * offset;

    //    // 衝突回避（めり込み防止）
    //    Vector3 direction = (desiredCameraPos - target.position).normalized;
    //    float desiredDistance = offset.magnitude;

    //    if (Physics.SphereCast(target.position, cameraCollisionRadius, direction, out RaycastHit hit, desiredDistance, collisionMask))
    //    {
    //        desiredCameraPos = target.position + direction * (hit.distance - cameraCollisionRadius);
    //    }

    //    // カメラの位置をスムーズに追従
    //    transform.position = Vector3.SmoothDamp(transform.position, desiredCameraPos, ref currentVelocity, smoothTime);

    //    // 注視点（胸元）補間
    //    Vector3 targetLookPoint = target.position + Vector3.up * 1.2f;
    //    smoothedLookTarget = Vector3.Lerp(smoothedLookTarget, targetLookPoint, Time.deltaTime * 10f);

    //    Quaternion targetRotation = Quaternion.LookRotation(smoothedLookTarget - transform.position);
    //    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
    //}
}