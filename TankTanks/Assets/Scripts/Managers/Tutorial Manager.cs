using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI tutorialText;

    [Header("Fade")]
    public Image fadeImage;
    public TextMeshProUGUI fadeText;

    [Header("Player")]
    public PlayerMovement4 player;
    public HitScanFinal gun;

    [Header("Tutorial Enemies")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    private bool enemiesCleared;

    private IEnumerator Start()
    {
        fadeImage.gameObject.SetActive(false);
        fadeText.gameObject.SetActive(false);

        yield return MovementStep();

        yield return MovementStep2();

        yield return ShootingStep();

        yield return KillEnemiesStep();

        yield return EndingSequence();
    }

    IEnumerator MovementStep()
    {
        tutorialText.text = "Move using WASD";

        yield return new WaitUntil(() => player.HasMoved);

        yield return new WaitForSeconds(1f);
    }

    IEnumerator MovementStep2()
    {
        tutorialText.text = "Dash using Space";

        yield return new WaitUntil(() => player.HasDashed);

        yield return new WaitForSeconds(1f);
    }

    IEnumerator ShootingStep()
    {
        tutorialText.text = "Shoot your weapon";

        yield return new WaitUntil(() => gun.HasShot);

        yield return new WaitForSeconds(1f);
    }

    IEnumerator KillEnemiesStep()
    {
        tutorialText.text = "Eliminate all enemies";

        SpawnEnemies();

        yield return new WaitUntil(() => enemiesCleared);

        tutorialText.text = "Objective Complete";

        yield return new WaitForSeconds(2f);
    }

    void SpawnEnemies()
    {
        foreach (Transform spawn in spawnPoints)
        {
            Instantiate(enemyPrefab, spawn.position, spawn.rotation);
        }

        enemiesCleared = false;
    }

    private void FixedUpdate()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        enemiesCleared = enemies.Length == 0;
    }

    IEnumerator EndingSequence()
    {
        tutorialText.text = "";

        fadeImage.gameObject.SetActive(true);
        fadeText.gameObject.SetActive(true);

        fadeImage.color = new Color(0, 0, 0, 0);
        fadeText.alpha = 0;

        fadeText.text =
            "Explore and kill your way through.\nYou shall find the way.";

        float timer = 0f;
        float fadeDuration = 2f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = timer / fadeDuration;

            fadeImage.color = new Color(0, 0, 0, alpha);
            fadeText.alpha = alpha;

            yield return null;
        }

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

