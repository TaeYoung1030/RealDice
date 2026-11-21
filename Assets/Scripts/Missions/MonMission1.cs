using System;
using UnityEngine;
using System.Collections;

public class MonMission1 : MonoBehaviour,Missions
{
    [Header("미션 1 전용 UI 데이터")]
    [SerializeField] Sprite Mission1_image;
    [SerializeField] string Mission1_text = "미션 1  : 괴물로 부터 도망가세요";

    [Header("해당 몬스터 소환")]
    [SerializeField] EnemyStateManager esm;
    [SerializeField] Transform spawnPoint;

    [Header("플레이어 및 몬스터 소환 위치")]
    [SerializeField] MissionItemSpawner itemSpawner;
    [SerializeField] PlayerRespawn playerRespawn;

    [Header("미션 성공/실패 UI")]
    [SerializeField] string passText = "미션을 클리어했습니다";
    [SerializeField] string failText = "괴물에게 잡혔습니다! 미션을 다시 시작합니다";

    private EnemyStateManager spawnedMonster;

    private int usedFilmCount;
    private Coroutine refillRoutine;
    private bool missionCompleted;

    //public static MonMission1 Instance;

    //public event Action<String> Changed;

    private void Awake()
    {
        //Instance = this;
    }
    public void StartMission()
   {
        missionCompleted = false;
        usedFilmCount = 0;

        PlayerInventory.Instance.FilmUsed -= OnFilmUsed;
        PlayerInventory.Instance.FilmUsed += OnFilmUsed;
        //중복 구독 방지

        UIManager.Instance.ShowUI(Mission1_image, Mission1_text);
        itemSpawner.SpawnItems();

        SpawnMonster();
        
        Debug.Log("미션1 진행중");
   }
    //필름 사용 처리
    private void OnFilmUsed()
    {
        if (missionCompleted)
            return;

        usedFilmCount++;

        if (usedFilmCount >= itemSpawner.FilmBatchSize &&
            refillRoutine == null)
        {
            refillRoutine = StartCoroutine(
                CheckFilmRefillRoutine());
        }
    }

    private IEnumerator CheckFilmRefillRoutine()
    {
        // TryUseFilm 이후 같은 프레임에서
        // 카메라 명중 판정과 TakeFlash가 실행될 때까지 기다린다.
        yield return null;

        refillRoutine = null;

        if (missionCompleted)
            yield break;

        if (spawnedMonster == null)
            yield break;

        // 다섯 번째 사진으로 몬스터를 죽였다면 생성하지 않는다.
        if (spawnedMonster.IsDead)
            yield break;

        usedFilmCount = 0;
        itemSpawner.SpawnFilmsOnly();

        Debug.Log("필름을 모두 사용했지만 몬스터가 살아 있어 필름이 다시 생성됩니다.");
    }

    public void EndMission()
    {
        missionCompleted = true;

        PlayerInventory.Instance.FilmUsed -= OnFilmUsed;

        if (refillRoutine != null)
        {
            StopCoroutine(refillRoutine);
            refillRoutine = null;
        }

        Debug.Log("미션1 클리어");
        SoundManager.Instance?.StopChaseBgm();
        itemSpawner.ClearItems();
        //UIManager에서 hideUI만들어서 UI 숨기기 
        //보드게임 주사위 굴리는 원래 상태로 돌아가기

        PlayerInventory.Instance.ResetMissionInventory();
        UIManager.Instance.HideMissionUI();

        UIManager.Instance.PassUI(passText, FinishMission);
        UIManager.Instance.HidePhotoProgress();
    }
    private void FinishMission()
    {
        GameManager.instance.SetState(GameState.TurnEnd);
        GameManager.instance.CompleteMission();
        GameManager.instance.ClearActiveMission();
    }

    public void FailMission()
    {
        usedFilmCount = 0;

        if (refillRoutine != null)
        {
            StopCoroutine(refillRoutine);
            refillRoutine = null;
        }

        UnsubscribeMonster();
        //오브젝트 초기화 및 ui초기화
        UIManager.Instance.HideMissionUI();
        SoundManager.Instance?.StopChaseBgm();

        PlayerInventory.Instance.ResetMissionInventory();
        playerRespawn.Respawn();

        if (spawnedMonster != null) Destroy(spawnedMonster.gameObject);

        itemSpawner.ResetItems();

        UIManager.Instance.FailUI(failText, RestartMission);
        UIManager.Instance.HidePhotoProgress();

    }

    private void UnsubscribeMonster()
    {
        if (spawnedMonster == null)
            return;

        spawnedMonster.MonsterDie -= EndMission;
        spawnedMonster.PlayerFail -= GameManager.instance.OnPlayerFail;

        spawnedMonster.FlashProgressChanged
            -= OnFlashProgressChanged;
    }

    private void RestartMission()
    {
        UIManager.Instance.ShowUI(Mission1_image, Mission1_text);
        SpawnMonster();
    }

    private void SpawnMonster()
    {
        spawnedMonster = Instantiate(esm, spawnPoint.position, spawnPoint.rotation);
        //이벤트 구독하기
        spawnedMonster.MonsterDie += EndMission;
        spawnedMonster.PlayerFail += GameManager.instance.OnPlayerFail;
        spawnedMonster.FlashProgressChanged += OnFlashProgressChanged;

        UIManager.Instance.ShowPhotoProgress(
        spawnedMonster.RequiredFlashHits);
    }

    private void OnFlashProgressChanged(
    int successCount,
    int requiredCount)
    {
        UIManager.Instance.UpdatePhotoProgress(successCount);
    }

    private void OnDestroy()
    {
        if (PlayerInventory.Instance != null)
        {
            PlayerInventory.Instance.FilmUsed -= OnFilmUsed;
        }
    }
}
