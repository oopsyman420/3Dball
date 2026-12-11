using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;

public class S0M : MonoBehaviour
{
    public Button btnStart;
    public Button btnExit;

    void Start()
    {
        btnStart.onClick.AddListener(OnStartClick);
        btnExit.onClick.AddListener(OnExitClick);
    }
    void Update()
    {
    }
    
    private void OnStartClick()
    {
        SceneManager.LoadScene("RollABall");
    }
    
    private void OnExitClick()
    {
        Application.Quit();
    }

}
