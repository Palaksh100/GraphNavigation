using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
public class SceneController : MonoBehaviour
{
    public static int CurrentLevel = 1;
    public static int UnlockedLevel = 1;
    public static SceneController Instance;
    public int feedback;
    public Animator FadeAnimator;
    public Animator SlidingAnimator;
    public float TransitionTime;
    void Awake()
    {
        Instance = this;
    }
    public void LoadScene(string name,Animator animator)
    {
        SceneManager.LoadSceneAsync(name);   
        StartCoroutine(SceneTransition(name, animator));
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void Play()
    {
        LoadScene("Level Menu",FadeAnimator);
    }
    public void StartLevel(int Level)
    {
        CurrentLevel = Level;
        LoadScene("Level" + Level.ToString(),FadeAnimator);
    }
    public void MainMenu()
    {
        LoadScene("Main Menu",FadeAnimator);
    }
    public void Complete(int n)
    {
        feedback = n;
        LoadScene("Win Screen",FadeAnimator);
    }

    public void Lose()
    {
        LoadScene("Lose Screen",FadeAnimator);
    }
    public void Restart()
    {
        StartLevel(CurrentLevel);
    }
    public void NextLevel()
    {
        StartLevel(CurrentLevel%6+1);
    }
    public void Instructions()
    {
        LoadScene("Instructions",FadeAnimator);
    }
    IEnumerator SceneTransition(string name,Animator Transition){
        if (Transition != null)
        {
            Transition.enabled = true;
            Transition.SetTrigger("Start");
            yield return new WaitForSeconds(TransitionTime);
        }
        SceneManager.LoadSceneAsync(name);   
    }
}
