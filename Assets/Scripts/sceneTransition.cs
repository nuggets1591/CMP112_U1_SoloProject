using System.Diagnostics.CodeAnalysis;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class sceneTransition : MonoBehaviour
{

    // Update is called once per frame
    void Update()
    {
        // when s is pressed moved to main world scene
        if (Keyboard.current.sKey.wasPressedThisFrame /*Input.GetKeyDown(KeyCode.S)*/)
        {
            SceneManager.LoadScene("mainWorld");
        }
    }
}
