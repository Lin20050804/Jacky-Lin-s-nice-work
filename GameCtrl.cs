using System.Collections;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameCtrl : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _GameText;

    [SerializeField] SimpleCarController PlayerCarCtrl;

    [SerializeField] AICarCtrl[] AICarArr;

    [SerializeField] GameObject[] CarArray;

    int CountdownDigit = 3;

    private void Start()
    {
        SpawnCars();
        StartCountdown();
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
        }
    }

    public void SpawnCars()
    {
        var rng = new System.Random();
        rng.Shuffle(CarArray);
        Vector3 PosBase = new Vector3(-44f, 0.9f, -3f);
        for (int i=0;i<CarArray.Length;i++)
        {
            var currentCar = CarArray[i];
            float offsetH = i % 2;
            float offsetV = i / 2;
            currentCar.transform.SetParent(null);
            currentCar.transform.position = PosBase + new Vector3(0f, 0f, offsetH * 6f) + new Vector3(offsetV * 8f, 0f, 0f);
            currentCar.SetActive(true);
        }
    }

    public void StartCountdown()
    {
        StartCoroutine(CountdownEnum());
    }

    IEnumerator CountdownEnum()
    {
        yield return new WaitForSeconds(1);
        _GameText.text = CountdownDigit.ToString();
        CountdownDigit--;
        yield return new WaitForSeconds(1);
        _GameText.text = CountdownDigit.ToString();
        CountdownDigit--;
        yield return new WaitForSeconds(1);
        _GameText.text = CountdownDigit.ToString();
        CountdownDigit--;
        yield return new WaitForSeconds(1);
        _GameText.text = CountdownDigit.ToString();
        yield return new WaitForSeconds(0.3f);
        _GameText.text = "";

        foreach (var aicar in AICarArr)
        {
            aicar.StartRace();
        }

        PlayerCarCtrl.SetFreeze(false);

        yield break;
    }

    public void ReachFinal(bool isPlayer)
    {
        foreach (var aicar in AICarArr)
        {
            aicar.StartRace();
        }

        PlayerCarCtrl.SetFreeze(true);

        if (isPlayer)
        {
            _GameText.text = "You Win";
        }
        else
        {
            _GameText.text = "You Lost";
        }

        StartCoroutine(GameOverEnum());
    }

    IEnumerator GameOverEnum()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadSceneAsync(0);
    }

}

static class RandomExtensions
{
    public static void Shuffle<T>(this System.Random rng, T[] array)
    {
        int n = array.Length;
        while (n > 1)
        {
            int k = rng.Next(n--);
            T temp = array[n];
            array[n] = array[k];
            array[k] = temp;
        }
    }
}

public static class GlobalVar
{
    public static Color SelectedColor = Color.red;
}