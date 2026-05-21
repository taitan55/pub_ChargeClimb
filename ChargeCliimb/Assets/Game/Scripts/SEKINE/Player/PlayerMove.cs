using Cysharp.Threading.Tasks;
//using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMove: MonoBehaviour
{
    public enum PlayerState
    {
        Idle,
        Walk,
        Jump,
        Fall,
        Climb,
        Charge
    }

    int[] chargePowers =
    {
        25,
        30,
        40,
        50
    };



    [SerializeField] private PlayerManager _manager;

    [SerializeField] private OptionToggle opToggle;

    [Header("Movement Settings")]//
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] private float airSpeed = 0.8f;
    [SerializeField] private float chargeWalkSpeed = 0.1f;

    [Header("Camera")]
    [SerializeField] Transform cameraTransform;




    [Header("JumpEffect")]
    //ジャンプ時のエフェクト関連
    [SerializeField] private ParticleSystem[] jumpEffect;
    [SerializeField] private GameObject chargeObj;
    [SerializeField] private ParticleSystem chargeEffct;
    [SerializeField] private ParticleSystem chargeEffct2;
    [SerializeField] private ParticleSystem nonPowerEffect;

    private Rigidbody rb;
    private bool _isGrounded;

    private Vector2 moveInput;

    private float jumpCharge = 0f;


    private int chargeNum;//現在のジャンプエフェクト管理変数
    private float jumpChargeSpeed = 20f; // 1秒あたりのプラス秒
    private float minJumpForce = 20;
    private float maxJumpForce = 50;

    private float climbCooldown = 0f;

    private float maxPower;//ジャンプkey入力時に値を取得


    PlayerAction controls;
    CapsuleCollider capsule;

    private PlayerState currentState = PlayerState.Idle;



    private int MaxChargePower
    {
        get { return chargePowers[chargePowers.Length - 1]; }
    }



    void Awake()
    {
        Init();
    }

    private void Init()
    {
        rb = GetComponent<Rigidbody>();
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        capsule = GetComponent<CapsuleCollider>();

        controls = new PlayerAction();
    }


    public void JumpTap()
    {
        // 「Player」アクションの「Move」アクションマップを有効
        controls.Player.Jump.Enable();
       // controls.Player.Jump.Enable();

        // 入力時に呼ばれるイベントを登録
        controls.Player.Jump.performed += OnJump; // 入力時
        controls.Player.Jump.canceled += OnJump;   // 離した時
      //  controls.Player.Jump.performed += OnJump;
    }


    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            StartJumpCharge();  // 初期化処理
        }
        else if (context.canceled)
        {
            PerformJump(); // 実行処理
        }
    }


    void Update()
    {
        //方向移動処理
        MoveAction();

        //地面にいるかの判定
        GroundCheck();

        //ジャンプの溜め処理
        ChargeUpdate();

        //待機時間の処理
        if (climbCooldown >= 0f) { climbCooldown -= Time.deltaTime; }
        //崖登りの最中でなければ登れるかの判定
        else if (currentState != PlayerState.Climb)
        {
            TryClimb();
        }
    }

    private void CancelCharge()
    {
        chargeObj.SetActive(false);
        if (jumpCharge >= MaxChargePower)
        {
            _manager.SE.NonSparkSE();
            chargeEffct2.Stop();
        }
        chargeNum = 0;
        currentState = PlayerState.Fall;
        _manager.Anim.ChangeAnim(currentState);
    }
  

    private void MoveAction()
    {
        if (currentState == PlayerState.Climb) return; // Climb中は絶対になにもしない 
        if (moveInput.sqrMagnitude < 0.01f) { 
           
            if (_isGrounded && currentState == PlayerState.Walk)
            {
                currentState = PlayerState.Idle;
                _manager.Anim.ChangeAnim(currentState);
            }
             return;
        }
       

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (forward * moveInput.y + right * moveInput.x).normalized;

        // 空中では移動速度を少し減らす（必要に応じて）
        float currentSpeed = _isGrounded ? moveSpeed : moveSpeed * airSpeed;

        // ジャンプの溜めている時は移動速度を少し減らす（必要に応じて）
        float currentChargeSpeed = currentState == PlayerState.Charge ? chargeWalkSpeed : 1;

        Vector3 targetPosition = rb.position + moveDirection * currentSpeed * currentChargeSpeed * Time.deltaTime;
        rb.MovePosition(targetPosition);

        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion toRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, toRotation, 10f * Time.deltaTime);
        }

        // 移動してる方向に向ける
        if ((moveDirection.magnitude > 0.1f) && currentState != PlayerState.Charge)
        {
            currentState = PlayerState.Walk;
            _manager.Anim.ChangeAnim(currentState);
        }
        

    }

    bool GroundCheck()
    {
       
        if (capsule == null) return false;

        float radius = capsule.radius;
        float height = capsule.height;
        Vector3 center = transform.position + capsule.center; // ここでcenter.yに+1の影響あり

        // CapsuleColliderの底面位置を正しく計算（center.yが高いのでheight分だけ引く）
        Vector3 bottomCenter = new Vector3(
            center.x,
            center.y - (height / 2) + 0.05f,
            center.z
        );

        float rayLength = 0.2f;

        Vector3[] rayOrigins = new Vector3[]
        {
        bottomCenter,
        bottomCenter + transform.right * radius * 0.7f,
        bottomCenter - transform.right * radius * 0.7f,
        bottomCenter + transform.forward * radius * 0.7f,
        bottomCenter - transform.forward * radius * 0.7f
        };

        foreach (var origin in rayOrigins)
        {
#if UNITY_EDITOR
            Debug.DrawRay(origin, Vector3.down * rayLength, UnityEngine.Color.red);
#endif
            if (Physics.Raycast(origin, Vector3.down, rayLength, groundLayer))
            {
                _isGrounded = true;
                return true;
            }
        }

        _isGrounded = false;
        return false;
    }
    
    public void StartJumpCharge()
    {
        GroundCheck(); // 今現在の状態を確実に取得
        if (!_isGrounded) return;


        //押し始めた時
        currentState = PlayerState.Charge;
        _manager.Anim.ChangeAnim(currentState);

        maxPower = _manager.Stam.CallMaxPower();//今の最大スタミナを取得

        jumpCharge = minJumpForce - 2;
    }

    public void PerformJump()
    {
        Debug.Log("out");
       
        // 離した瞬間：ジャンプ実行
        if (currentState == PlayerState.Charge)
        {
         
            chargeObj.SetActive(false);
            if (jumpCharge >= 50)
            {
                _manager.SE.ChargeJumpSE();
                _manager.SE.NonSparkSE();
                chargeEffct2.Stop();
            }
            else
            {
                _manager.SE.NormalJumpSE();
            }

            chargeNum = 0;

            if (jumpCharge < minJumpForce)
            {
                jumpCharge = minJumpForce;
            }
            else if (jumpCharge > maxJumpForce)
            {
                jumpCharge = maxJumpForce;
            }



            if (!_manager.Stam.UsePower(jumpCharge))
            {//スタミナがなければリターン
                currentState = PlayerState.Idle;
                _manager.Anim.ChangeAnim(currentState);
                return;
            }

            //一段階以上溜まっていたらエフェクトを出す
            if (jumpCharge >= chargePowers[0])
            {
                jumpEffect[0].Play();//ジャンプ時のエフェクト
                if (jumpCharge >= maxJumpForce)
                {
                    jumpEffect[1].Play();//最大ジャンプ時のエフェクト
                }
            }


            currentState = PlayerState.Jump;
            _manager.Anim.ChangeAnim(currentState);

            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * jumpCharge, ForceMode.Impulse);

            Debug.Log($"ジャンプ！パワー:{jumpCharge} ");
        }
    }

    private void ChargeUpdate()
    {
        if (currentState == PlayerState.Climb) return;
        if (!_isGrounded && currentState != PlayerState.Charge)
        {
            currentState = PlayerState.Fall;
            _manager.Anim.ChangeAnim(currentState);
            return;
        }

        if (currentState == PlayerState.Fall || currentState == PlayerState.Jump)
        {//着地したなら
            currentState = PlayerState.Idle;
            _manager.Anim.ChangeAnim(currentState);
        }

        if (currentState == PlayerState.Climb) return; // Climb中は絶対になにもしない



        if (opToggle.blPause) return; // ポーズ中なら無効化

        // 押している時
        if (currentState == PlayerState.Charge)
        {
            jumpCharge += Time.deltaTime * jumpChargeSpeed;

            //最大スタミナ以上を使用しようとしたらキャンセル
            if (maxPower <= jumpCharge&&jumpCharge<=maxJumpForce)//50以上は無効な数字として扱うようにする
            {
                CancelCharge();
                nonPowerEffect.Play();
                _manager.SE.CanselSE();
                return;
            }

            // 溜め中に空中に出たらキャンセル（オプション）
            if (currentState == PlayerState.Charge && !_isGrounded)
            {
                CancelCharge();
                return;
            }

            //エフェクトのカラー変更
            var main = chargeEffct.main;
            var gradientColor = new ParticleSystem.MinMaxGradient();

            //単色、グラデーション、ランダムなど5つのモードがある
            gradientColor.mode = ParticleSystemGradientMode.Color;

            
            if (chargeNum < chargePowers.Length&&jumpCharge >= chargePowers[chargeNum])
            {

                chargeNum++;

                _manager.SE.ChargeSE();
                chargeObj.SetActive(true);

                switch(chargeNum)
                {
                    case 1:
                         gradientColor.color = UnityEngine.Color.yellow;//モードによって参照する値が異なる
                        break;
                    case 2:
                         gradientColor.color = UnityEngine.Color.green;//モードによって参照する値が異なる
                        break;
                    case 3:
                         gradientColor.color = UnityEngine.Color.cyan;//モードによって参照する値が異なる
                        break;
                    case 4:
                         gradientColor.color = UnityEngine.Color.magenta;//モードによって参照する値が異なる
                        //エフェクトとSEを別で追加
                         _manager.SE.ChargeMaxSE();
                         _manager.SE.SparkSE();
                         chargeEffct2.Play();
                        break;
                }
                main.startColor = gradientColor;
            }

      

        }

    }


    void TryClimb()
    {
        if (currentState != PlayerState.Fall) return;

        Vector3 eyePos = transform.position + new Vector3(0, 0.5f, 0);
        Vector3 rayStart = transform.position + Vector3.up * 0.3f - transform.forward * 0.1f;
        float rayLength = 0.4f;

        float[] forwardDistances = new float[] { 0.3f, 0.5f, 0.7f, 1.25f };

        RaycastHit selectedHit = new RaycastHit();
        bool foundHit = false;
        int hitIndex = -1;

        for (int i = 0; i < forwardDistances.Length; i++)
        {
            float dist = forwardDistances[i];
            Vector3 origin = rayStart + transform.forward * dist;
#if UNITY_EDITOR
            Debug.DrawRay(origin, Vector3.down * rayLength, UnityEngine.Color.magenta);
#endif

            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength, groundLayer))
            {
                selectedHit = hit;
                foundHit = true;
                hitIndex = i;
                break;
            }
        }

        if (!foundHit)
        {
            Debug.Log("登れない：Rayが当たってない（A）");
            return;
        }

        // 崖の天面にRayを落とす：climbCheckではなく selectedHit.point を使う
        Vector3 climbCheckPos = selectedHit.point + Vector3.up * 0.1f;
#if UNITY_EDITOR
        Debug.DrawRay(climbCheckPos, -Vector3.up * 1f, UnityEngine.Color.red);
#endif
        if (!Physics.Raycast(climbCheckPos, -Vector3.up, 1f, groundLayer))
        {
            Debug.Log("登れない：上から見下ろしたRayが当たってない（B）");
            return;
        }

        if (Physics.Raycast(eyePos, transform.forward, 0.25f))
        {
            Debug.Log("登れない：目の前に壁がある（C）");
            return;
        }

        if (Physics.Raycast(climbCheckPos, Vector3.up, 1f))
        {
            Debug.Log("登れない：頭上に障害物がある（D）");
            return;
        }

        if (!IsClimbableByHeight(selectedHit.point))//斜めの床や多角形の床に乗っている際の誤作動を減らすためのもの
        {
            Debug.Log("登る高さが足りないためキャンセル（高さ差）");
            return;
        }

        Debug.Log("崖登り：条件クリア（E）");

        StartClimbSequence(selectedHit, hitIndex, forwardDistances);
    }

    void StartClimbSequence(RaycastHit selectedHit, int hitIndex, float[] forwardDistances)
    {
        Vector3 rayStart = transform.position + Vector3.up * 0.3f;
        Vector3 currentPos = transform.position;
        Vector3 teleportPos = currentPos;

        if (hitIndex > 0)
        {
            float prevDist = forwardDistances[hitIndex - 1];
            teleportPos = rayStart + transform.forward * prevDist;
            teleportPos.y = currentPos.y;
        }

        float forwardOffset = forwardDistances[hitIndex];
        if (hitIndex > 0)
        {
            float prevOffset = forwardDistances[hitIndex - 1];
            forwardOffset -= prevOffset;
        }

        float playerCenterOffset = 0.8f;
        Vector3 climbUpPos = new Vector3(
            teleportPos.x,
            selectedHit.point.y + playerCenterOffset,
            teleportPos.z
        );

        Vector3 climbForwardPos = climbUpPos + transform.forward * forwardOffset;

        // 登る先の空間チェック
        Vector3 checkCenter = climbForwardPos + Vector3.down * 0.2f;
        Vector3 checkBoxSize = new Vector3(0.3f, 0.3f, 0.3f);

        if (Physics.CheckBox(checkCenter, checkBoxSize, Quaternion.identity, groundLayer))
        {
            Debug.LogWarning("登り先に壁があるためキャンセルします");
            return;
        }

        currentState = PlayerState.Climb;
        _manager.Anim.ChangeAnim(currentState);
        _ = ClimbFullSequenceAsync(currentPos, teleportPos, new Vector3(climbUpPos.x, climbUpPos.y - 0.5f, climbUpPos.z), climbForwardPos);//強引に高さの変更下にめり込んだ場合は最重要変更要素
    }

    private async UniTaskVoid ClimbFullSequenceAsync(
    Vector3 startPos,
    Vector3 moveToWallPos,
    Vector3 climbUpPos,
    Vector3 climbForwardPos
)
    {


        float duration1 = 0.1f;
        float elapsed = 0f;
        while (elapsed < duration1)
        {
            Vector3 nextPos = Vector3.Lerp(startPos, moveToWallPos, elapsed / duration1);
            rb.MovePosition(nextPos);
            elapsed += Time.deltaTime;
            await UniTask.Yield();
        }
        rb.MovePosition(moveToWallPos);

        rb.isKinematic = true;

        float duration2 = 0.25f;
        elapsed = 0f;
        while (elapsed < duration2)
        {
            Vector3 nextPos = Vector3.Lerp(rb.position, climbUpPos, elapsed / duration2);
            rb.MovePosition(nextPos);
            elapsed += Time.deltaTime;
            await UniTask.Yield();
        }
        rb.MovePosition(climbUpPos);

        float duration3 = 0.25f;
        elapsed = 0f;
        while (elapsed < duration3)
        {
            Vector3 nextPos = Vector3.Lerp(rb.position, climbForwardPos, elapsed / duration3);
            rb.MovePosition(nextPos);
            elapsed += Time.deltaTime;
            await UniTask.Yield();
        }
        rb.MovePosition(climbForwardPos);

        // 登り終わり、地面にいるか下向きRayで確認
        bool grounded = false;
        int maxCheck = 10;
        int tries = 0;
        while (!grounded && tries < maxCheck)
        {
            grounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.3f, groundLayer);
            tries++;
            await UniTask.Yield();
        }

        //currentState=PlayerState.Idle;
        rb.isKinematic = false;
        //_isClimbing = false;
        climbCooldown = 0.5f;

        currentState = PlayerState.Idle;
        _manager.Anim.ChangeAnim(currentState);

        Debug.Log("崖登り完了");
    }



    bool IsClimbableByHeight(Vector3 climbPoint, float minHeight = 0.2f)
    {
        float heightDifference = climbPoint.y - transform.position.y;
        return heightDifference >= minHeight;
    }
}
