using UnityEngine;
public class Sensor_Player : MonoBehaviour
{
    private bool m_activated = true;

    public bool State()
    {
        return m_activated;
    }

    public void Disable(float duration)
    {
        StartCoroutine(DisableRoutine(duration));
    }

    private IEnumerator DisableRoutine(float duration)
    {
        m_activated = false;
        yield return new WaitForSeconds(duration);
        m_activated = true;
    }
}
