using TMPro;
using UnityEngine;

public class UpdateUI : MonoBehaviour
{

    [SerializeField] private ParkourCounter parkourControl;

    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI coinText;
    [SerializeField] private TextMeshProUGUI timerPart1Text;
    [SerializeField] private TextMeshProUGUI timerPart2Text;
    [SerializeField] private TextMeshProUGUI timerPart3Text;


    private float timer = 0f;
    private float timerPart1 = 0f;
    private float timerPart2 = 0f;
    private float timerPart3 = 0f;
    private int coinCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        coinCount = parkourControl.coinCount;
        timer = parkourControl.timeCounter;
        timerPart1 = parkourControl.part1Time;
        timerPart2 = parkourControl.part2Time;
        timerPart3 = parkourControl.part3Time;

        timerText.text = "Overall time: " + timer.ToString("F2") + "s";
        timerPart1Text.text = "Part 1: " + timerPart1.ToString("F2") + "s";
        timerPart2Text.text = "Part 2: " + timerPart2.ToString("F2") + "s";
        timerPart3Text.text = "Part 3: " + timerPart3.ToString("F2") + "s";
        coinText.text = "Coins: " + coinCount.ToString();

    }
}
