using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameSystem : MonoBehaviour
{
    // のこり
    // ・上から落とす:消した数だけ：済
    // ・スコア:消した数×100：済
    // ・ドラッグの時
    // 　・Ballを少し大きくする
    // 　・色をかえる
    // ・弾けるエフェクト
    // ・パラメータ調節
    // ・音（リクエストがあれば）

    [SerializeField] BallGenerator ballGenerator = default;
    bool isDragging;
    [SerializeField] List<Ball> removeBalls = new List<Ball>();
    Ball currentDraggingBall;
    [SerializeField] int gpoint;
    int score;
    int gold;

    [SerializeField] Text endStageText = default;

    [SerializeField] Text scoreText = default;
    [SerializeField] Text endScoreText = default;

    [SerializeField] Text goldText = default;
    [SerializeField] Text endGoldText = default;

    [SerializeField] GameObject pointEffectPrefab = default;
    [SerializeField] Text timerText = default;

    //いらんかも？
    //    [SerializeField] Text ChanceScoreText = default;



    [SerializeField] Text PointText = default;

    int timeCount;

    [SerializeField] GameObject resultPanel = default;

    bool gameOver;
    public int ballPoint;
    public int skillPoint;
    public int skillUp;
    public int skillEndUp;

    public int skillNo;

    public int chanceScore;

    public int sum;

    public Text StageText;
    public QAManager qaManager;
    public SkillManager skillManager;

    public SkillScrollBar skillScrollBar;


    GameManager gameManager;
    SaveManager saveManager;
    PlayFabLogin playFabLogin;

    public GameObject SkillTarget;
    public GameObject SkillGame;

    public float SkillRange;
    //スキル発動時の特典
    public int SkillBonus;



    public bool timeStop;

    //   public saveManager.QUEST quest;


    public Item PslotOne;


    void Start()
    {
        gameManager = GameManager.instance;
        saveManager = SaveManager.instance;
        playFabLogin = PlayFabLogin.instance;

        StageText.text = gameManager.Quest + "-" + gameManager.Stage;
        PointText.text = "";
        chanceScore = 0;
        ballPoint = 0;
        //スキルポイント追加量
        skillPoint = 0;
        //スキルポイント増加量
        skillUp = 10;
        skillEndUp = 5;
        SkillRange = 1f;
        skillScrollBar.Zero();
        SkillGame.SetActive(false);

        timeStop = true;

        //音楽
        SoundManager.instance.PlayBGM(SoundManager.BGM.Main);
        timeCount = 60;
        score = 0;
        gold = 0;
        gpoint = 1;

        AddChangeScore(0);
        Quest();
        AddScore(0);
        AddGold(0);

        PslotOne = saveManager.GetPslotOne();
        Debug.Log(PslotOne.MyItemName);

        ballGenerator.SetPartnerSprite(PslotOne);

        StartCoroutine(ballGenerator.Spawns(ParamsSO.Entity.initBallCount, ParamsSO.Entity.bombProbability, PslotOne));
        StartCoroutine(CountDown());



        //MyItemImage

    }


    /*
     * クエストの選択時の独自のデータを渡します。
     * 
     */
    public void Quest()
    {
        string Stage = gameManager.Quest + "-" + gameManager.Stage;
        switch (Stage)
        {
            case "1-1":
                chanceScore = 10;
                break;
            case "1-2":
                chanceScore = 7;
                break;
            case "1-3":
                chanceScore = 8;
                break;
        }
        QaChange();
        //        AddChangeScore(chanceScore);

    }

    /*
     * ゲーム中のカウントダウンです。
     */

    IEnumerator CountDown()
    {
        while (timeCount > 0)
        {
            yield return new WaitForSeconds(1);

            if (timeStop)
            {
                timeCount--;
                timerText.text = timeCount.ToString();
            }


        }
        Debug.Log("タイムアップ");
        gameOver = true;
        resultPanel.SetActive(true);

        endStageText.text = "Stage " + gameManager.Quest + "-" + gameManager.Stage;
        endScoreText.text = "Score: " + scoreText.text;
        endGoldText.text = "Gold: " + goldText.text;


        saveManager.SetScores(gameManager.Quest, gameManager.Stage, score);
        int sum = saveManager.GetScores(gameManager.Quest, gameManager.Stage);

        saveManager.SetGold(gold);
        playFabLogin.SubmitScore(gameManager.Quest, sum);
    }

    /*
     * ホームに戻るボタンです。
     */
    public void OnHomeButton()
    {
        SceneManager.LoadScene("Home");
    }

    /*
     * リトライボタンです。
     */
    public void OnRetryButton()
    {
        //同じシーンを再読み込み
        SceneManager.LoadScene("Main");
    }


    /*
     * スコア計算時に使用していたが
     * 一緒の場合のみなので廃止している
     */
    int ChangeChanceScore(int ballPoint, int chanceScore)
    {
        if (ballPoint != chanceScore)
        {
            return 0;
        }
        return chanceScore;
    }


    void AddChangeScore(int point)
    {
        chanceScore = point;
        //        ChanceScoreText.text = chanceScore.ToString();
    }
    void AddScore(int point)
    {
        score += point;
        scoreText.text = score.ToString();
    }

    void AddGold(int point)
    {
        gold += point;
        goldText.text = gold.ToString();
    }

    void Update()
    {

        if (gameOver)
        {
            return; //この関数での処理をここで終わる
        }

        if (Input.GetMouseButtonDown(0))
        {
            // 右クリックを押し込んだ時
            OnDragBigin();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            // 右クリックを離した時
            OnDragEnd();
        }
        else if (isDragging)
        {
            OnDragging();
        }
    }

    /*
     * checkによってQAを変える
     * 
     */
    void QaChange()
    {
        int check = Random.Range(0, 2);

        //check = 3;

        if (check == 0) sum = qaManager.QaPura(chanceScore);
        if (check == 1) sum = qaManager.QaMaina(chanceScore);
        if (check == 2) sum = qaManager.QaKake(chanceScore);
        if (check == 3) sum = qaManager.QaWaru(chanceScore);

        Debug.Log("答え:" + sum);


    }

    void OnDragBigin()
    {
        if (!timeStop)
        {
            return;
        }
        // マウスによるオブジェクトの判定
        // ・Ray
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        if (hit && hit.collider.GetComponent<Ball>())
        {
            Ball ball = hit.collider.GetComponent<Ball>();
            if (ball.IsBomb())
            {
                //爆破
                Explosion(ball);
            }
            else
            {
                AddRemoveBall(ball);
                isDragging = true;

            }
        }
    }
    void OnDragging()
    {
        if (!timeStop)
        {
            return;
        }

        // Debug.Log("ドラッグ中");
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        if (hit && hit.collider.GetComponent<Ball>())
        {
            // ・同じ種類&距離が近かったらListに追加
            //  ・何と？=>現在ドラッグしているオブジェクトと 
            Ball ball = hit.collider.GetComponent<Ball>();

            // 同じ種類
            //          if (ball.id == currentDraggingBall.id)
            //          {
            // 距離が近い
            float distance = Vector2.Distance(ball.transform.position, currentDraggingBall.transform.position);
            if (distance < ParamsSO.Entity.ballDistance)
            {
                AddRemoveBall(ball);
            }
            //          }
        }
    }
    void OnDragEnd()
    {
        if (!timeStop)
        {
            return;
        }

        int removeCount = removeBalls.Count;
        //ballPointが答えと一致する場合
        if (ballPoint == sum)
        {

            //if (removeCount >= 2)
            //{

            for (int i = 0; i < removeCount; i++)
            {
                removeBalls[i].Explosion();
            }
            StartCoroutine(ballGenerator.Spawns(removeCount, ParamsSO.Entity.bombProbability, PslotOne));
            int score = removeCount * ParamsSO.Entity.scorePoint;

            //一緒の場合のみなので廃止
            //                score += ChangeChanceScore(ballPoint, chanceScore) * 300;
            Debug.Log("skillゲット：" + skillPoint);
            skillPoint = skillPoint + skillEndUp;

            skillScrollBar.Up(skillPoint);

            QaChange();

            AddScore(score);
            AddGold(gpoint);
            SpawnPointEffect(removeBalls[removeBalls.Count - 1].transform.position, score);
            SoundManager.instance.PlaySE(SoundManager.SE.Destroy);
            //}
        }
        for (int i = 0; i < removeCount; i++)
        {
            removeBalls[i].GetComponent<SpriteRenderer>().color = Color.white;
            removeBalls[i].transform.localScale = Vector3.one;

        }
        ballPoint = 0;
        skillPoint = 0;
        removeBalls.Clear();
        isDragging = false;
    }

    void AddRemoveBall(Ball ball)
    {
        currentDraggingBall = ball;
        if (removeBalls.Contains(ball) == false)
        {
            ballPoint += ball.id;
            if (ball.id == 0)
            {
                skillPoint = skillPoint + skillUp * 2;
            }

            PointText.text = ballPoint.ToString();
            //            Debug.Log(ballPoint);
            ball.transform.localScale = Vector3.one * 1.4f;
            ball.GetComponent<SpriteRenderer>().color = Color.yellow;
            removeBalls.Add(ball);
            SoundManager.instance.PlaySE(SoundManager.SE.Touch);

        }
    }

    void Explosion(Ball bomb)
    {
        List<Ball> explosionList = new List<Ball>();
        //ボムを中心に爆発するballを集める
        Collider2D[] hitObj = Physics2D.OverlapCircleAll(bomb.transform.position, ParamsSO.Entity.bombRange);
        //爆発する

        for (int i = 0; i < hitObj.Length; i++)
        {
            Ball ball = hitObj[i].GetComponent<Ball>();

            if (ball)
            {
                if (ball.id == 0)
                {
                    skillPoint = skillPoint + skillUp * 2;
                }

                explosionList.Add(ball);
            }
        }
        int removeCount = explosionList.Count;
        for (int i = 0; i < removeCount; i++)
        {
            explosionList[i].Explosion();
        }
        StartCoroutine(ballGenerator.Spawns(removeCount, ParamsSO.Entity.bombProbability, PslotOne));
        int score = removeCount * ParamsSO.Entity.scorePoint;
        AddScore(score);
        AddGold(gpoint);

        SpawnPointEffect(bomb.transform.position, score);
        SoundManager.instance.PlaySE(SoundManager.SE.Destroy);

        Debug.Log("爆発でskillゲット：" + skillPoint);
        skillPoint = skillPoint + skillEndUp;
        skillScrollBar.Up(skillPoint);

        skillPoint = 0;
    }


    public void PreSkill()
    {

        skillNo = 1;

        Debug.Log("スキル発動");
        if (skillScrollBar.MaxCheck())
        {
            return;
        }

        skillScrollBar.Zero();
        OnDragEnd();
        SkillGame.SetActive(true);
        timeStop = false;



        skillManager.SkillStart(skillNo);

        //時間ストップ
        //        StartCoroutine(SkillStart());
    }


    //IEnumerator SkillStart()
    //{
    //    //スキル開始
    //    //OnDragEnd();
    //    //SkillGame.SetActive(true);
    //    //timeStop = false;

    //    yield return new WaitForSeconds(1);
    //    SkillBegin();

    //    yield return new WaitForSeconds(5);
    //    SkillEnd();
    //    timeStop = true;

    //}

    //public void SkillBegin()
    //{
    //    SkillBonus = 2;
    //}


    public void SkillEnd(int bonus)
    {
        SkillBonus = bonus;
        timeStop = true;

        if (SkillBonus == 1)
        {
            SkillRange = 2.5f;
        }
        else if (SkillBonus == 2)
        {
            SkillRange = 4f;
        }
        else
        {
            SkillRange = 1f;
        }

        SkillGame.SetActive(false);
        List<Ball> explosionList = new List<Ball>();

        //ボムを中心に爆発するballを集める
        Collider2D[] hitObj = Physics2D.OverlapCircleAll(SkillTarget.transform.position, SkillRange);
        //爆発する

        for (int i = 0; i < hitObj.Length; i++)
        {
            Ball ball = hitObj[i].GetComponent<Ball>();

            if (ball)
            {
                if (ball.id == 0)
                {
                    skillPoint = skillPoint + skillUp * 2;
                }

                explosionList.Add(ball);
            }
        }
        int removeCount = explosionList.Count;
        for (int i = 0; i < removeCount; i++)
        {
            explosionList[i].Explosion();
        }
        StartCoroutine(ballGenerator.Spawns(removeCount, ParamsSO.Entity.bombProbability, PslotOne));
        int score = removeCount * ParamsSO.Entity.scorePoint;
        AddScore(score);
        AddGold(gpoint);

        SpawnPointEffect(SkillTarget.transform.position, score);

        SoundManager.instance.PlaySE(SoundManager.SE.Destroy);

        Debug.Log("爆発でskillゲット：" + skillPoint);
        skillPoint = skillPoint + skillEndUp;
        skillScrollBar.Up(skillPoint);

        skillPoint = 0;
    }



    void SpawnPointEffect(Vector2 position, int score)
    {
        GameObject effectObj = Instantiate(pointEffectPrefab, position, Quaternion.identity);
        PointEffect pointEffect = effectObj.GetComponent<PointEffect>();
        pointEffect.Show(score);
    }
}