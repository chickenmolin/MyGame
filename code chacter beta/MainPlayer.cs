using UnityEngine;

public class MainPlayer : MonoBehaviour
{
    // Biến cấu hình cho nhân vật
    [SerializeField] float m_speed = 4.0f;        		// Tốc độ di chuyển của nhân vật
    [SerializeField] float m_jumpForce = 7.5f;    		// Lực nhảy của nhân vật
	[SerializeField] private float maxHoldTime = 0.5f;  // Thời gian tối đa giữ phím nhảy
	[SerializeField] private float minJumpForce = 5.0f;  // Lực nhảy tối thiểu
	[SerializeField] private float maxJumpForce = 15.0f; // Lực nhảy tối đa
    [SerializeField] GameObject m_slideDust;      		// Hiệu ứng bụi khi trượt tường
	[SerializeField] private float dashForce = 10.0f;    // Lực dash
    [SerializeField] private float dashDuration = 0.2f; // Thời gian dash
    [SerializeField] private float cooldownDash = 1.0f; // Thời gian hồi giữa các lần dash
    

    // Các biến liên quan tới điều khiển và trạng thái của nhân vật
    private Animator m_animator;                  // Điều khiển hoạt hình của nhân vật
    private Rigidbody2D m_body2d;                 // Điều khiển vật lý của nhân vật
    private Sensor_Player m_groundSensor;         // Cảm biến mặt đất
    private bool m_grounded = false;              // Kiểm tra xem nhân vật có đang tiếp đất
	private bool isJumping = false; 			  // Trạng thái nhảy của nhân vật
	private bool jumpHeld = false;  			   // Kiểm tra xem người chơi có giữ phím nhảy
	private float currentHoldTime = 0.0f;  		  // Thời gian hiện tại giữ phím nhảy
	private float dashCooldownTimer = 0.0f; 	  // Biến đếm thời gian hồi dash
	private bool canDash = true; 					// Biến để kiểm tra nhân vật có thể dash hay không
    private bool isDashing = false; 			  // Kiểm tra trạng thái dash
    private float dashTime = 0.0f; 				  // Thời gian hiện tại của dash
    private int m_facingDirection = 1;            // Hướng mà nhân vật đang đối mặt (1 = phải, -1 = trái)
    private float m_timeSinceAttack = 0.0f;       // Thời gian kể từ lần tấn công cuối cùng
	private bool hasSlideDustEffect = false;		// Biến kiểm tra hiệu ứng bụi đã được tạo hay chưa
	private SpriteRenderer m_spriteRenderer;

    // Tham chiếu tới PlayerInput để xử lý đầu vào
    private PlayerInput playerInput;

    // Phương thức Start được gọi khi trò chơi bắt đầu
    void Start()
    {
        // Lấy tham chiếu tới Animator và Rigidbody của nhân vật
        m_animator = GetComponent<Animator>();
        m_body2d = GetComponent<Rigidbody2D>();
		m_spriteRenderer = GetComponent<SpriteRenderer>();  // Lấy SpriteRenderer một lần duy nhất
        // Tìm và lấy cảm biến mặt đất từ đối tượng con
        m_groundSensor = transform.Find("GroundSensor").GetComponent<Sensor_Player>();

        // Lấy tham chiếu tới PlayerInput để xử lý điều khiển
        playerInput = GetComponent<PlayerInput>();
    }

    // Phương thức Update được gọi mỗi khung hình để xử lý logic điều khiển
    void Update()
    {
        // Tăng thời gian kể từ lần tấn công gần nhất
        m_timeSinceAttack += Time.deltaTime;

        // Kiểm tra trạng thái tiếp đất
        CheckGrounded();

        // Xử lý các hành động và chuyển động của nhân vật
        HandleMovement();
        HandleDashInput();
        HandleJumpInput();
        HandleActions();

        // Giảm thời gian hồi dash
        if (dashCooldownTimer > 0)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
    }

    // Phương thức FixedUpdate được gọi theo chu kỳ cố định cho cập nhật vật lý
    void FixedUpdate()
	{
		if (!isDashing && m_grounded)
		{
			// Cập nhật vận tốc khi nhân vật đứng trên mặt đất (Cần rõ ràng trong việc điều chỉnh vận tốc)
			m_body2d.velocity = new Vector2(m_body2d.velocity.x, m_body2d.velocity.y);
		}
		else if (!m_grounded) // Khi nhân vật đang nhảy
		{
			// Cập nhật vận tốc dọc theo X và Y cho trường hợp nhảy
			m_body2d.velocity = new Vector2(m_body2d.velocity.x, m_body2d.velocity.y);
		}
	}

    // Kiểm tra trạng thái tiếp đất của nhân vật
    void CheckGrounded()
    {
        bool wasGrounded = m_grounded; // Lưu lại trạng thái trước đó
		m_grounded = m_groundSensor.State(); // Cập nhật trạng thái hiện tại

		// Nếu trạng thái tiếp đất đã thay đổi
		if (wasGrounded != m_grounded)
		{
			m_animator.SetBool("Grounded", m_grounded); // Cập nhật trạng thái trong Animator
		}
    }

    // Xử lý di chuyển của nhân vật
    void HandleMovement()
	{
		// Nhận giá trị đầu vào di chuyển từ PlayerInput
		float inputX = playerInput.Horizontal;

		// Đổi hướng nhân vật dựa trên hướng di chuyển
		if (inputX > 0)
		{
			m_spriteRenderer.flipX = false;
			m_facingDirection = 1;  // Hướng về phía phải
		}
		else if (inputX < 0)
		{
			m_spriteRenderer.flipX = true;
			m_facingDirection = -1;  // Hướng về phía trái
		}

		// Di chuyển bình thường khi không dash
		if (!isDashing && m_grounded)
		{
			// Cập nhật vận tốc X cho nhân vật
			m_body2d.velocity = new Vector2(inputX * m_speed, m_body2d.velocity.y);  // Chỉ thay đổi vận tốc X
		}
		else if (!m_grounded) // Khi nhân vật đang nhảy
		{
			// Đảm bảo rằng vận tốc theo X không thay đổi quá nhiều khi đang nhảy
			m_body2d.velocity = new Vector2(inputX * m_speed, m_body2d.velocity.y);
		}
		else if (isDashing) // Khi nhân vật đang dash
		{
			// Dash không thay đổi vận tốc Y mà chỉ có vận tốc X
			m_body2d.velocity = new Vector2(m_facingDirection * dashForce, m_body2d.velocity.y);
		}

		// Cập nhật tốc độ theo trục Y lên Animator
		m_animator.SetFloat("AirSpeedY", m_body2d.velocity.y);  // Cập nhật tốc độ dọc trục Y
	}


	// Xử lý các hành động của nhân vật như nhảy.
	void HandleJumpInput()
	{
		// Nếu người chơi nhấn phím nhảy và nhân vật đang tiếp đất
		if (playerInput.JumpPressed && m_grounded)
		{
			isJumping = true; // Đánh dấu bắt đầu nhảy
			jumpHeld = true; // Đánh dấu người chơi đang giữ phím
			currentHoldTime = 0.0f; // Đặt lại thời gian giữ phím
			m_animator.SetTrigger("Jump"); // Kích hoạt hoạt hình nhảy
			m_grounded = false; // Đặt trạng thái tiếp đất thành false
			m_animator.SetBool("Grounded", m_grounded); // Cập nhật trong Animator
		}

		// Nếu người chơi tiếp tục giữ phím nhảy
		if (playerInput.JumpHeld && isJumping && jumpHeld)
		{
			// Tăng thời gian giữ phím nhảy
			currentHoldTime += Time.deltaTime;

			// Giới hạn thời gian giữ phím không vượt quá maxHoldTime
			if (currentHoldTime > maxHoldTime)
			{
				currentHoldTime = maxHoldTime;
			}
		}

		// Khi người chơi thả phím nhảy hoặc thời gian giữ đạt tối đa
		if (playerInput.JumpReleased && isJumping && m_grounded)
		{
			jumpHeld = false;

			// Tính toán lực nhảy dựa trên thời gian giữ phím (sử dụng Lerp để làm mượt)
			float jumpForce = Mathf.Lerp(minJumpForce, maxJumpForce, currentHoldTime / maxHoldTime);

			// Áp dụng lực nhảy lên nhân vật
			m_body2d.velocity = new Vector2(m_body2d.velocity.x, jumpForce);

			// Tạm thời vô hiệu hóa cảm biến mặt đất để tránh việc nhân vật lập tức bị coi là tiếp đất
			m_groundSensor.Disable(0.2f * Time.deltaTime);

			isJumping = false; // Đánh dấu kết thúc nhảy
		}
	}


	// Xử lý các hành động của nhân vật như dash.
    void HandleDashInput()
    {
        // Kiểm tra người chơi nhấn phím dash (phím Left Shift)
        if (playerInput.DashPressed && !isDashing && dashCooldownTimer <= 0)
        {
            StartCoroutine(Dash());
			if ( !isDashing && dashCooldownTimer <= 0)
				dashCooldownTimer = cooldownDash; // Đặt lại thời gian hồi dash
        }
    }

    // Coroutine để xử lý hành động dash
    IEnumerator Dash()
    {
        isDashing = true; // Kích hoạt trạng thái dash
        dashTime = 0.0f; // Đặt lại thời gian dash
        m_animator.SetTrigger("Dash"); // Kích hoạt hoạt hình dash

        // Áp dụng vận tốc dash ngay lập tức
        m_body2d.velocity = new Vector2(m_facingDirection * dashForce, m_body2d.velocity.y);

        // Đếm thời gian dash
        while (dashTime < dashDuration)
        {
            dashTime += Time.deltaTime;
            yield return null; // Chờ đến khung hình tiếp theo
        }

        isDashing = false; // Kết thúc trạng thái dash
        dashCooldownTimer = cooldownDash; // Đặt lại thời gian hồi dash
    }

    // Xử lý các hành động của nhân vật như tấn công,  đỡ đòn
    void HandleActions()
    {

        // Xử lý hành động tấn công
        if (playerInput.AttackPressed && m_timeSinceAttack > 0.25f && !m_animator.GetBool("IdleBlock"))
        {
            m_animator.SetTrigger("Attack1");  // Kích hoạt hoạt hình tấn công
            m_timeSinceAttack = 0.0f;  // Đặt lại thời gian tấn công
        }

        // Xử lý hành động đỡ đòn
		if (playerInput.BlockPressed)
		{
			// Kiểm tra trạng thái đỡ đòn trước khi đặt lại để tránh gọi nhiều lần
			if (!m_animator.GetBool("IdleBlock"))
			{
				m_animator.SetTrigger("Block");  // Kích hoạt hoạt hình đỡ đòn
				m_animator.SetBool("IdleBlock", true);  // Đặt trạng thái đỡ đòn khi nhân vật đang đứng yên
			}
		}
		else if (playerInput.BlockReleased)
		{
			if (m_animator.GetBool("IdleBlock"))
			{
				m_animator.SetBool("IdleBlock", false);  // Hủy trạng thái đỡ đòn khi người chơi thả phím
			}
		}
    }

    // Sự kiện hoạt hình: Gọi trong hoạt hình trượt để tạo hiệu ứng bụi
    void AE_SlideDust()
	{
		// Kiểm tra xem hiệu ứng bụi đã được tạo hay chưa
		if (hasSlideDustEffect)
			return;  // Nếu đã có hiệu ứng bụi, không tạo mới

		// Sử dụng vị trí của cảm biến mặt đất để tạo hiệu ứng bụi
		Vector3 spawnPosition = m_groundSensor.transform.position;

		// Tạo ra hiệu ứng bụi
		if (m_slideDust != null)
		{
			GameObject dust = Instantiate(m_slideDust, spawnPosition, Quaternion.identity) as GameObject;
			dust.transform.localScale = new Vector3(m_facingDirection, 1, 1); // Điều chỉnh hướng của hiệu ứng bụi
		}

		// Đánh dấu hiệu ứng bụi đã được tạo ra
		hasSlideDustEffect = true;
	}

	// Khi hoạt hình trượt kết thúc, đặt lại biến kiểm tra để có thể tạo lại hiệu ứng bụi
	void OnSlideAnimationEnd()
	{
		// Đặt lại trạng thái kiểm tra
		hasSlideDustEffect = false;
	}

}
