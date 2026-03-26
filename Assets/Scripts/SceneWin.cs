using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneWin : MonoBehaviour
{
    public string SceneName;

    public void OpenSampleScene()
    {
        SceneManager.LoadScene(SceneName);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene(SceneName);
        }
    }
}
