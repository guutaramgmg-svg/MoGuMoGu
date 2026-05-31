using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameSystem : MonoBehaviour
{

    [SerializeField] BallGenerator ballGenerator = default;
    // ドラック中かどうか
    bool isDragging;
    
    // 現在選択中のボール一覧
    [SerializeField] List<Ball> removeBalls = new List<Ball>();

    // 最後に選択したボール
    Ball currentDraggingBall;

    #region スコア関連
    // 獲得ゴールド
    [SerializeField] int gpoint;
 
    // 現在のスコア
    int score;

    // 現在ゴールド
    int gold;

    #endregion

    #region UI
    [SerializeField] Text endStageText = default;
    [SerializeField] Text scoreText = default;
    [SerializeField] Text endScoreText = default;
    [SerializeField] Text goldText = default;
    [SerializeField] Text endGoldText = default;
    [SerializeField] GameObject pointEffectPrefab = default;
    [SerializeField] Text timerText = default;
    [SerializeField] Text PointText = default;

    #endregion


    int timeCount;

    [SerializeField] GameObject resultPanel = default;

    bool gameOver;

    #region ボールの選択関連
    // 現在選択中ボールの合計
    public int ballPoint;    
    // 問題の正解値
    public int chanceScore;
    // 問題の計算結果
    public int sum;
    
    #endregion

    #region スキル関連    
    public int skillPoint;
    
    // 通常獲得スキルポイント
    public int skillUp;

    // 削除成功時獲得ポイント
    public int skillEndUp;

    // 使用スキル番号
    public int skillNo;

    #endregion

    public Text StageText;
    public QAManager qaManager;
    public SkillManager skillManager;
    public SkillScrollBar skillScrollBar;


    #region クラス関連

    GameManager gameManager;
    SaveManager saveManager;
    PlayFabLogin playFabLogin;
    
    #endregion
       
    #region スキル対象
    public GameObject SkillTarget;
    public GameObject SkillGame;

    #endregion

        
    public float SkillRange;
    public int SkillBonus;
    public bool timeStop;


    #region プレイヤー装備

    public Item PslotOne;

    #endregion

    void Start()
    {
        gameManager = GameManager.instance;
        saveManager = SaveManager.instance;
        playFabLogin = PlayFabLogin.instance;

        StageText.text = gameManager.Quest + "-" + gameManager.Stage;
        PointText.text = "";
        chanceScore = 0;
        ballPoint = 0;

        //�X�L���|�C���g�ǉ���
        skillPoint = 0;

        //�X�L���|�C���g������
        skillUp = 10;
        skillEndUp = 5;
        SkillRange = 1f;
        skillScrollBar.Zero();
        SkillGame.SetActive(false);

        timeStop = true;

        //���y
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


    }


    /// <summary>
    /// ステージごとの目標値(正解値)を設定する
    /// 設定後、問題文を生成する
    /// </summary>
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

    }


    /// <summary>
    /// 制限時間を1秒ことに減らす
    /// 時間切れになるとリザルト画面を表示する
    /// </summary>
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
    
    /// <summary>
    /// ホーム画面へ戻る
    /// </summary>
    public void OnHomeButton()
    {
        SceneManager.LoadScene("Home");
    }

    /// <summary>
    /// 現在のステージをリスタートする
    /// </summary>
    public void OnRetryButton()
    {
        SceneManager.LoadScene("Main");
    }

    /// <summary>
    /// 選択したボールの合計値が正解値と一致した場合のみ
    /// ボーナススコアを返す
    /// </summary>
    /// <param name="ballPoint">選択したボールの合計</param>
    /// <param name="chanceScore">問題の正解値</param>
    /// <returns>一致時はボーナス値、不一致時は0</returns>
    int ChangeChanceScore(int ballPoint, int chanceScore)
    {
        if (ballPoint != chanceScore)
        {
            return 0;
        }
        return chanceScore;
    }

    /// <summary>
    /// スコアを加算し、UIを更新する
    /// </summary>
    /// <param name="point">設定する正解値</param>
    void AddChangeScore(int point)
    {
        chanceScore = point;
    }
    
    /// <summary>
    /// スコアを加算し、UIを更新する
    /// </summary>
    /// <param name="point">加算するスコア</param>
    void AddScore(int point)
    {
        score += point;
        scoreText.text = score.ToString();
    }

    /// <summary>
    /// ゴールドを加算し、UIを更新する
    /// </summary>
    /// <param name="point"></param>
    void AddGold(int point)
    {
        gold += point;
        goldText.text = gold.ToString();
    }

    /// <summary>
    /// 更新
    /// </summary>
    void Update()
    {

        if (gameOver)
        {
            return; //���̊֐��ł̏����������ŏI���
        }

        if (Input.GetMouseButtonDown(0))
        {
            // �E�N���b�N���������񂾎�
            OnDragBigin();
        }
        else if (Input.GetMouseButtonUp(0))
        {
            // �E�N���b�N�𗣂�����
            OnDragEnd();
        }
        else if (isDragging)
        {
            OnDragging();
        }
    }

    /// <summary>
    /// ランダムに計算問題を生成し、正解値を設定する
    /// </summary>
    void QaChange()
    {
        int check = Random.Range(0, 2);
        if (check == 0) sum = qaManager.QaPura(chanceScore);
        if (check == 1) sum = qaManager.QaMaina(chanceScore);
        if (check == 2) sum = qaManager.QaKake(chanceScore);
        if (check == 3) sum = qaManager.QaWaru(chanceScore);

        Debug.Log("問題の答え:" + sum);
    }

    /// <summary>
    /// ドラッグ開始時の処理
    /// </summary>
    void OnDragBigin()
    {
        // スキル演出中など操作不可の場合は終了
        if (!timeStop)
        {
            return;
        }

        // マウス座標をワールド座標へ変換
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // マウス位置のオブジェクトを取得
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
        if (hit && hit.collider.GetComponent<Ball>())
        {
            Ball ball = hit.collider.GetComponent<Ball>();
            if (ball.IsBomb())
            {
                Explosion(ball);
            }
            else
            {
                AddRemoveBall(ball);
                isDragging = true;

            }
        }
    }

    /// <summary>
    /// ドラッグ中の処理
    /// 現在選択中のボールに近いボールを選択リストへ追加する
    /// </summary>
    void OnDragging()
    {
        // スキル演出中など操作不可の場合は終了
        if (!timeStop)
        {
            return;
        }

        // スキル演出中など操作不可の場合は終了
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        // マウス位置のオブジェクトを取得
        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

        // ボールが選択されている場合
        if (hit && hit.collider.GetComponent<Ball>())
        {
            Ball ball = hit.collider.GetComponent<Ball>();

            // 最後に選択したボールとの距離を計算
            float distance = Vector2.Distance(ball.transform.position, currentDraggingBall.transform.position);

            // 一定距離以内なら選択リストへ追加
            if (distance < ParamsSO.Entity.ballDistance)
            {
                AddRemoveBall(ball);
            }
        }
    }

    /// <summary>
    /// ドラッグ終了時の処理
    /// 正解ならボールを削除してスコア、ゴールドを加算する
    /// </summary>
    void OnDragEnd()
    {
        // スキル演出中など操作不可の場合は終了
        if (!timeStop)
        {
            return;
        }

        int removeCount = removeBalls.Count;

        // 選択したボールの合計値が問題の答えと一致した場合は
        if (ballPoint == sum)
        {
            // 選択中のボールを削除
            for (int i = 0; i < removeCount; i++)
            {
                removeBalls[i].Explosion();
            }

            // 削除した数だけ新しいボールを生成
            StartCoroutine(ballGenerator.Spawns(removeCount, ParamsSO.Entity.bombProbability, PslotOne));

            // 獲得スコア計算
            int score = removeCount * ParamsSO.Entity.scorePoint;
            
            // スキルポイント加算
            Debug.Log("スキルポイント加算" + skillEndUp);
            skillPoint = skillPoint + skillEndUp;
            skillScrollBar.Up(skillPoint);

            // 次の問題を生成
            QaChange();

            // スコア・ゴールド加算
            AddScore(score);
            AddGold(gpoint);

            // 得点エフェクト表示
            SpawnPointEffect(removeBalls[removeBalls.Count - 1].transform.position, score);

            // 効果音再生
            SoundManager.instance.PlaySE(SoundManager.SE.Destroy);
        }

        // 選択状態解除
        for (int i = 0; i < removeCount; i++)
        {
            removeBalls[i].GetComponent<SpriteRenderer>().color = Color.white;
            removeBalls[i].transform.localScale = Vector3.one;

        }
        // 各種パラメータをリセット
        ballPoint = 0;
        skillPoint = 0;
        removeBalls.Clear();
        isDragging = false;
    }


    /// <summary>
    /// ボールを選択リストに追加する
    /// 選択時にポイント計算と見た目の変更を行う
    /// </summary>
    /// <param name="ball"></param>
    void AddRemoveBall(Ball ball)
    {
        currentDraggingBall = ball;

        // 未洗濯のボールのみ追加
        if (removeBalls.Contains(ball) == false)
        {
            // 合計値に加算
            ballPoint += ball.id;

            // 特殊ボールならスキルポイント加算
            if (ball.id == 0)
            {
                skillPoint = skillPoint + skillUp * 2;
            }

            // 合計値をUIへ反映
            PointText.text = ballPoint.ToString();
            
            // 選択中の見た目に変更
            ball.transform.localScale = Vector3.one * 1.4f;
            ball.GetComponent<SpriteRenderer>().color = Color.yellow;

            // 選択リストへ追加
            removeBalls.Add(ball);

            // 選択SE再生
            SoundManager.instance.PlaySE(SoundManager.SE.Touch);

        }
    }


    /// <summary>
    /// ボムボールの爆発処理
    /// 爆発範囲内のボールを削除し、スコアとスキルポイントを加算する
    /// </summary>
    /// <param name="bomb"></param>
    void Explosion(Ball bomb)
    {
        List<Ball> explosionList = new List<Ball>();

        // 爆破範囲内のボールを取得
        Collider2D[] hitObj = Physics2D.OverlapCircleAll(bomb.transform.position, ParamsSO.Entity.bombRange);

        // 削除対象のボールを収集
        for (int i = 0; i < hitObj.Length; i++)
        {
            Ball ball = hitObj[i].GetComponent<Ball>();

            if (ball)
            {
                // 特殊ボールならスキルポイント加算
                if (ball.id == 0)
                {
                    skillPoint = skillPoint + skillUp * 2;
                }

                explosionList.Add(ball);
            }
        }
        int removeCount = explosionList.Count;
        
        // ボールを削除
        for (int i = 0; i < removeCount; i++)
        {
            explosionList[i].Explosion();
        }

        // 削除数に応じて新しいボールを生成
        StartCoroutine(ballGenerator.Spawns(removeCount, ParamsSO.Entity.bombProbability, PslotOne));
        
        // スコア・ゴールド加算
        int score = removeCount * ParamsSO.Entity.scorePoint;
        AddScore(score);
        AddGold(gpoint);

        // エフェクトとSE再生
        SpawnPointEffect(bomb.transform.position, score);
        SoundManager.instance.PlaySE(SoundManager.SE.Destroy);

        // スキルポイント加算
        skillPoint = skillPoint + skillEndUp;
        skillScrollBar.Up(skillPoint);

        // スキルポイント初期化
        skillPoint = 0;
    }

    /// <summary>
    /// スキル発動前の準備処理
    /// ゲージを消費してスキルミニゲームを開始する
    /// </summary>
    public void PreSkill()
    {
        // 使用するスキル番号を設定
        skillNo = 1;

        Debug.Log("スキル発動");

        // スキルゲージが不足している場合は終了
        if (skillScrollBar.MaxCheck())
        {
            return;
        }

        // スキルゲージリセット
        skillScrollBar.Zero();

        // 現在のボール選択状態を解除
        OnDragEnd();

        // スキル画面を表示
        SkillGame.SetActive(true);

        // ゲーム時間を停止
        timeStop = false;
        
        // スキル開始
        skillManager.SkillStart(skillNo);

    }


    /// <summary>
    /// スキル終了処理
    /// ミニゲームの結果に応じて攻撃範囲を決定し、範囲内のボールを削除する
    /// </summary>
    /// <param name="bonus">スキル結果によるボーナス値</param>
    public void SkillEnd(int bonus)
    {
        // ミニゲーム結果を保存
        SkillBonus = bonus;

        // ゲーム再開
        timeStop = true;

        // ボーナスに応じて攻撃範囲を設定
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
        
        // スキル画面を閉じる
        SkillGame.SetActive(false);

        //攻撃範囲内のボールを取得
        List<Ball> explosionList = new List<Ball>();
        Collider2D[] hitObj = Physics2D.OverlapCircleAll(SkillTarget.transform.position, SkillRange);
        
        // スキル範囲内のボールを取得
        for (int i = 0; i < hitObj.Length; i++)
        {
            Ball ball = hitObj[i].GetComponent<Ball>();

            if (ball)
            {
                // 特殊ボールならスキルポイント加算
                if (ball.id == 0)
                {
                    skillPoint = skillPoint + skillUp * 2;
                }

                // 削除対象リストへ追加
                explosionList.Add(ball);
            }
        }

        // 削除対象のボール数を取得
        int removeCount = explosionList.Count;

        // 対象ボールを削除
        for (int i = 0; i < removeCount; i++)
        {
            explosionList[i].Explosion();
        }

        // 削除数に応じて新しいボールを生成
        StartCoroutine(ballGenerator.Spawns(removeCount, ParamsSO.Entity.bombProbability, PslotOne));

        // 削除数に応じて新しいボールを生成
        int score = removeCount * ParamsSO.Entity.scorePoint;
        
        // スコアとゴールドを加算
        AddScore(score);
        AddGold(gpoint);
        
        // 得点エフェクトを表示
        SpawnPointEffect(SkillTarget.transform.position, score);

        // 効果音を再生
        SoundManager.instance.PlaySE(SoundManager.SE.Destroy);
        
        // スキルポイントを加算してゲージ更新
        skillPoint = skillPoint + skillEndUp;
        skillScrollBar.Up(skillPoint);

        // スキルポイントをリセット
        skillPoint = 0;
    }

    // スコア獲得エフェクトを生成して表示する
    void SpawnPointEffect(Vector2 position, int score)
    {
        GameObject effectObj = Instantiate(pointEffectPrefab, position, Quaternion.identity);
        PointEffect pointEffect = effectObj.GetComponent<PointEffect>();
        pointEffect.Show(score);
    }
}