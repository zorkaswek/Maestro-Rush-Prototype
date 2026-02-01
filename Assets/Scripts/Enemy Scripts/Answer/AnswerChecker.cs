using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AnswerChecker : MonoBehaviour
{
    public event Action<AnswerBox> OnPartialAnswerCorrect;
    public event Action<AnswerBox> OnInputIncorrect;
    public event Action OnAnswerCorrect;
    public event Action OnTimeLimitExceeded;

    protected List<AnswerBox> answerBoxes = new List<AnswerBox>();
    private Queue<Vector3> spawnLocations;
    private Queue<Vector3> spawnScales;
    private Queue<AnswerComparison> comparitors;
    private Queue<GameObject> HintPrefabsQueue;

    [SerializeField] protected Transform spawnPoint;
    [SerializeField] protected QuestionDefinition question;
    [SerializeField] protected GameObject answerBoxPrefab;
    [SerializeField] protected List<GameObject> HintPrefabs;
    [SerializeField] protected int answerTimeLimit = 30;

    protected List<List<BulletInfo>> Answer;

    protected int initialBoxes = 1;
    protected int boxesToSpawn = 0;

    private int nextAnswerIndex = 0;

    protected virtual void Awake()
    {
        Answer = question.GenerateAnswer();

        HintPrefabsQueue = new Queue<GameObject>(HintPrefabs);

        spawnLocations = new Queue<Vector3>(DefineLocationsAnswerBoxes());
        spawnScales = new Queue<Vector3>(DefineScalesAnswerBoxes(spawnLocations.Count));
        comparitors = new Queue<AnswerComparison>(DefineComparitorsAnswerBoxes());

        SpawnInitialAnswerBoxes();

        // Start Timer.
        StartCoroutine(TimeLimitRoutine(answerTimeLimit));
    }

    // Spawn the answer boxes directly when the attack starts
    protected void SpawnInitialAnswerBoxes()
    {
        for (int i = 0; i < initialBoxes; i++)
        {
            SpawnNextBox();
        }
    }

    private void SpawnNextBox()
    {
        if (spawnLocations.Count == 0) return;

        Vector3 location = spawnLocations.Dequeue();
        Vector3 scale = spawnScales.Dequeue();
        AnswerComparison comparitor = comparitors.Dequeue();
        GameObject hint = HintPrefabsQueue.Dequeue();
        AddAnswerBox(location, scale, comparitor, hint, nextAnswerIndex++);
    }

    private void AddAnswerBox(Vector3 spawnLocation, Vector3 scale, AnswerComparison answerComparison, GameObject hint, int answerIndex)
    {
        AnswerBox answerBox = Instantiate(answerBoxPrefab, spawnLocation, Quaternion.identity).GetComponent<AnswerBox>();

        // 2. Spawn hint as child
        HintObject hintObj = Instantiate(hint, answerBox.transform).GetComponent<HintObject>();

        // 3. Let the QUESTION configure the hint
        question.ConfigureHint(hintObj, Answer[answerIndex]);

        answerBox.Initialise(Answer[answerIndex], answerComparison, answerIndex);

        answerBox.OnCorrectAnswer += HandlePartialAnswer;

        answerBoxes.Add(answerBox);
    }

    private void HandlePartialAnswer(AnswerBox answerBox)
    {
        OnPartialAnswerCorrect?.Invoke(answerBox);
        RemoveAnswerBox(answerBox);
        CheckAnswer(answerBox);
    }

    protected void RemoveAnswerBox(AnswerBox answerBox)
    {
        answerBox.OnCorrectAnswer -= HandlePartialAnswer;
        answerBoxes.Remove(answerBox);
        Destroy(answerBox.gameObject);
    }

    private void CheckAnswer(AnswerBox answerBox)
    {
        if (boxesToSpawn > 0)
        {
            SpawnNextBox();
            boxesToSpawn--;
        }

        // Answer is complete when there are no answer boxes left or answer boxes to spawn.
        if (answerBoxes.Count <= 0 && boxesToSpawn <= 0)
        {
            HandleCompleteAnswer();
        }
    }

    /// <summary>
    /// Calculate, or use default values for locations of all the answer boxes you want to spawn. QUEUE LENGTH MUST
    /// NOT EXCCEED initialBoxes + boxesToSpawn.
    /// </summary>
    /// <returns>List of locations for your answer Boxes.</returns>
    protected abstract List<Vector3> DefineLocationsAnswerBoxes();

    /// <summary>
    /// Give the IAnswerComparison for each answerbox that you will spawn. This way you can spawn an answer box that tests a single pitch
    /// note and another can test a chord or any other test in the future.
    /// </summary>
    /// <returns>List of IAnswerComparisons for your answer Boxes.</returns>
    protected abstract List<AnswerComparison> DefineComparitorsAnswerBoxes();
    protected virtual List<Vector3> DefineScalesAnswerBoxes(int answerBoxesCount)
    {
        List<Vector3> scales = new List<Vector3>();
        for (int i = 0; i < answerBoxesCount; i++)
        {
            scales.Add(new Vector3(1,1,1)); // default scale
        }
        return scales;
    }

    protected virtual void HandleCompleteAnswer()
    {
        OnAnswerCorrect?.Invoke();
        CancelAttack();
    }

    protected void CancelAttack()
    {
        RemoveAllAnswerBoxes();
    }

    private void RemoveAllAnswerBoxes()
    {
        foreach (AnswerBox answerBox in answerBoxes)
        {
            answerBox.OnCorrectAnswer -= HandlePartialAnswer;
            Destroy(answerBox.gameObject);
        }
        answerBoxes.Clear();
    }

    protected void RaiseAnswerCorrect()
    {
        OnAnswerCorrect?.Invoke();
    }

    private IEnumerator TimeLimitRoutine(int timeLimit)
    {
        yield return new WaitForSeconds(timeLimit);
        print("invoke attack");
        OnTimeLimitExceeded?.Invoke();
        CancelAttack();
    }
}
