using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Add this line!

public class SceneSwitcher : MonoBehaviour
{

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float speed =1f;

    private void Awake()
    {
      canvasGroup.alpha= 1f;

    }

    private void Start()
    {

    StartCoroutine(FadeIn());
      }

     IEnumerator FadeIn()
 {
  while(canvasGroup.alpha>0f)
  {
    canvasGroup.alpha -= speed*Time.unscaledDeltaTime;
    yield return null;
  }
canvasGroup.alpha=0f;

 }

 
 IEnumerator FadeOut(string sceneName )
 {

 while(canvasGroup.alpha<1f)
 {
  canvasGroup.alpha += speed*Time.unscaledDeltaTime;
  yield return null;

 }
   if (!Application.CanStreamedLevelBeLoaded(sceneName))
   {
    Debug.LogError("Scene not found in active build profile or shared scene list: " + sceneName);
    yield break;
   }

   SceneManager.LoadScene(sceneName);

  }
   public void SceneLoader(string sceneName)
   {
    if (AudioManager.Instance != null)
    {
        AudioManager.Instance.PlayButtonClick();
    }

    sceneName = ResolveSceneName(sceneName);
    StartCoroutine(FadeOut(sceneName));
   }

   static string ResolveSceneName(string sceneName)
   {
    if (sceneName == "MainMenu")
    {
        return "MainManu";
    }

    return sceneName;
   }

   public void QuitGame()
   {
      if (AudioManager.Instance != null)
      {
          AudioManager.Instance.PlayButtonClick();
      }

#if UNITY_EDITOR
      UnityEditor.EditorApplication.isPlaying = false;
#else
      Application.Quit();
#endif
   }
}


// using UnityEngine;
// using UnityEngine.SceneManagement;
// using System.Collections;

// public class SceneSwitcher : MonoBehaviour
// {
//     [SerializeField] CanvasGroup canvasGroup;
//     [SerializeField] float speed = 1f;

//     private void Awake()
//     {
//         // Ensure the screen starts full color (or clear) before fading in
//         if (canvasGroup != null)
//             canvasGroup.alpha = 1f;
//     }

//     private void Start()
//     {
//         StartCoroutine(FadeIn());
//     }

//     // Fades the screen from black/color to clear
//     IEnumerator FadeIn()
//     {
//         while (canvasGroup.alpha > 0f)
//         {
//             canvasGroup.alpha -= speed * Time.deltaTime;
//             yield return null;
//         }
//     }

//     // This is the function your "Play" button should call
//     public void SceneLoader(string sceneName)
//     {
//         StartCoroutine(SwitchSceneWithFade(sceneName));
//     }

//     // This handles the transition logic
//     IEnumerator SwitchSceneWithFade(string sceneName)
//     {
//         // 1. Run the FadeOut logic (fade to black/color)
//         while (canvasGroup.alpha < 1f)
//         {
//             canvasGroup.alpha += speed * Time.deltaTime;
//             yield return null;
//         }

//         // 2. ONLY load the scene once the alpha is finally 1
//         SceneManager.LoadScene(sceneName);
//     }

//     public void QuitGame()
//     {
//         Application.Quit();
//         Debug.Log("Game is exiting..."); // Useful for testing in the editor
//     }
// }