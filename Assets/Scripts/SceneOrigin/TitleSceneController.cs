using Manager;
using ScriptableObjects.Audio;
using SoundPlay;
using UnityEngine;
using UnityEngine.UI;

namespace SceneOrigin
{
    public class TitleSceneController : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button exitButton;

        private SoundObject mainBGMObject;
        
        private void Start()
        {
            startButton.onClick.AddListener(() => SceneController.LoadScene(SceneType.Main));
            exitButton.onClick.AddListener(Application.Quit);

            mainBGMObject = AudioManager.Instance.Play(SoundType.TitleBGM, Vector3.zero);
            
            DataManager.Instance.ChangeHp(100f);
            DataManager.Instance.ChangeHunger(100f);
            DataManager.Instance.ChangeThirst(100f);
        }

        private void OnDestroy()
        {
            startButton.onClick.RemoveAllListeners();
            exitButton.onClick.RemoveAllListeners();
            
            mainBGMObject?.Stop();
        }
    }
}
