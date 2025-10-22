using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameBoard gameBoard;
    [SerializeField] private TextMeshProUGUI patternText;

    // Методы для паттернов
    public void OnNextPattern()
    {
        Debug.Log("🔄 Кнопка Next Pattern нажата");
        if (gameBoard != null)
        {
            gameBoard.NextPattern();
            UpdatePatternText();
gameBoard.StopSimulation();
        }
    }

    public void OnPreviousPattern()
    {
        Debug.Log("🔄 Кнопка Previous Pattern нажата");
        if (gameBoard != null)
        {
            gameBoard.PreviousPattern();
            UpdatePatternText();
gameBoard.StopSimulation();
        }

    }

    public void OnRandomPattern()
    {
        Debug.Log("🎲 Кнопка Random Pattern нажата");
        if (gameBoard != null)
        {
gameBoard.StopSimulation();
            gameBoard.SetRandomPattern();
            UpdatePatternText();
        }

    }

    // Методы для управления симуляцией
    public void OnStart()
    {
        Debug.Log("🎮 КНОПКА START НАЖАТА!");
        if (gameBoard != null)
        {
            gameBoard.StartSimulation();
        }
        else
        {
            Debug.LogError("❌ GameBoard не подключен!");
        }
    }

    public void OnStop()
    {
        Debug.Log("🛑 Кнопка Stop нажата");
        if (gameBoard != null)
        {
            gameBoard.StopSimulation();
        }
    }

    public void OnPlayPause()
    {
        Debug.Log("⏯️ Кнопка Play/Pause нажата");
        if (gameBoard != null)
        {
            gameBoard.ToggleSimulation();
        }
    }

    public void OnNextStep()
    {
        Debug.Log("➡️ Кнопка Next Step нажата");
        if (gameBoard != null)
        {
            gameBoard.NextStep();
        }
    }

    private void UpdatePatternText()
    {
        if (patternText != null)
            patternText.text = "Pattern Changed!";
    }

    // Простой тестовый метод
    public void TestSimpleMethod()
    {
        Debug.Log("🎯 ПРОСТОЙ ТЕСТ СРАБОТАЛ!");
    }
}