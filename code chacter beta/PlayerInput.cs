using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    // Các biến lưu trữ giá trị đầu vào (input) từ người chơi
    public float Horizontal { get; private set; }  // Biến lưu trữ giá trị trục ngang (phím trái/phải)
    public bool JumpPressed { get; private set; }  // Kiểm tra người chơi nhấn phím nhảy (space)
    public bool AttackPressed { get; private set; }  // Kiểm tra người chơi nhấn phím tấn công (chuột trái)
    public bool BlockPressed { get; private set; }  // Kiểm tra người chơi nhấn phím đỡ đòn (chuột phải)
    public bool BlockReleased { get; private set; }  // Kiểm tra người chơi nhả phím đỡ đòn (chuột phải)
    public bool DashPressed { get; private set; }  // Kiểm tra người chơi nhấn phím dash (left shift)
    public bool HurtPressed { get; private set; }  // Kiểm tra người chơi nhấn phím bị thương (phím Q)
    public bool DeathPressed { get; private set; }  // Kiểm tra người chơi nhấn phím chết (phím E)

    // Phương thức Update được gọi mỗi khung hình để cập nhật trạng thái đầu vào của người chơi
    void Update()
    {
        // Lấy giá trị từ trục ngang (trái/phải) thông qua phím A và D hoặc mũi tên trái/phải
        Horizontal = Input.GetAxis("Horizontal");

        // Kiểm tra xem người chơi có nhấn phím nhảy (space) không
        JumpPressed = Input.GetKeyDown(KeyCode.Space);

        // Kiểm tra xem người chơi có nhấn chuột trái (tấn công) không
        AttackPressed = Input.GetMouseButtonDown(0);

        // Kiểm tra xem người chơi có nhấn chuột phải (đỡ đòn) không
        BlockPressed = Input.GetMouseButtonDown(1);

        // Kiểm tra xem người chơi có nhả chuột phải (dừng đỡ đòn) không
        DashPressed = Input.GetMouseButtonUp(1);

        // Kiểm tra xem người chơi có nhấn phím lộn nhào (left shift) không
        RollPressed = Input.GetKeyDown(KeyCode.LeftShift);

        // Kiểm tra xem người chơi có nhấn phím bị thương (phím Q) không
        HurtPressed = Input.GetKeyDown(KeyCode.Q);

        // Kiểm tra xem người chơi có nhấn phím chết (phím E) không
        DeathPressed = Input.GetKeyDown(KeyCode.E);
    }
}
