using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] SEHub SEHub;

    [Header("ジャンプ力")]
    public float jumpPower = 10f;

    [Header("対応タグ")]
    public string targetTag = "Player";

    [SerializeField] private ParticleSystem eff;
    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.collider.CompareTag("Player")) return;

        Rigidbody rb = collision.rigidbody;
        if (rb == null) return;

        if (SEHub == null) { Debug.Log("SEHubのアタッチミス"); return; }
       
        SEHub.Trampoline();

        eff.transform.position = this.gameObject.transform.position;
        eff.Play();
        // トランポリンのローカル「上方向」をジャンプ方向とする
        Vector3 jumpDirection = transform.up.normalized;

        // プレイヤーのY方向の速度をリセット（落下速度打ち消しなど）
        Vector3 newVelocity = rb.velocity;
        newVelocity.y = 0;
        rb.velocity = newVelocity;

        // 上方向にジャンプ力を加える
        rb.AddForce(jumpDirection * jumpPower, ForceMode.Impulse);
    }
}
