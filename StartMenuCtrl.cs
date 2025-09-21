using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuCtrl : MonoBehaviour
{
    [SerializeField] MeshRenderer _renderer;

    [SerializeField]
    Color[] ColorArray;

    Material _material;

    int ColorIndex = 0;

    private void Start()
    {
        _material = Instantiate(_renderer.material);
        _renderer.material = _material;
        _renderer.material.color = ColorArray[ColorIndex];
    }

    public void ChangeColor()
    {
        ColorIndex++;
        if(ColorIndex>=ColorArray.Length)
            ColorIndex = 0;
        _renderer.material.color = ColorArray[ColorIndex];
        GlobalVar.SelectedColor= ColorArray[ColorIndex];
    }

    public void PressStart()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void PressExit()
    {
        Application.Quit();
    }
}
