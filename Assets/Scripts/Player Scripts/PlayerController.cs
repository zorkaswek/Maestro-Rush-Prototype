using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    public GameObject m_GotHitScreen;

    private void OnTriggerEnter(Collider other)
    {
        CameraShake cameraShake = Camera.main.GetComponent<CameraShake>();
        if(other.gameObject.tag == "Boss Attacks" && cameraShake != null)
        {
            GotHurt();
            cameraShake.TriggerShake();
        }
    }

    private void GotHurt()
    {
        var color = m_GotHitScreen.GetComponent<Image>().color;
        color.a = 1.0f;

        m_GotHitScreen.GetComponent<Image>().color = color;
    }
    
    // Update is called once per frame
    void Update()
    {
        if(m_GotHitScreen != null)
        {
            if(m_GotHitScreen.GetComponent<Image>().color.a > 0.0f)
            {
                var color = m_GotHitScreen.GetComponent<Image>().color;
                color.a -= 0.01f;

                m_GotHitScreen.GetComponent<Image>().color = color;
            }
        }
    }
}
