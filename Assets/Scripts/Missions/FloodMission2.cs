using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class FloodMission2 : MonoBehaviour, Missions
{
    //상태변화를 조정한다면 현재 어떤 상태인지 파악 필요. 종료시 상태를 원래대로 돌려서 초기화 필요함
    private enum FloodState
    {
        Idle,
        Rising,
        Lowering,
        Waiting
    }

    [Header("물 에셋 관련")]
    [SerializeField] GameObject FloodAsset;
    [SerializeField] Transform FloodTransform;
    [SerializeField] float riseHeight;
    //목표 높이까지 상승하는데 걸리는 시간
    [SerializeField] float riseDuration;
    [SerializeField] float DrownTimer;

    private GameObject floodObject;
    //현재까지 상승한 시간
    private float elapsedTime;

    private Vector3 startPos;
    private Vector3 endPos;

    private FloodState currentState = FloodState.Idle;

    public void StartMission()
    {
        SpawnFlood();

        elapsedTime = 0f;
        currentState = FloodState.Rising;
    }

    private void Update()
    {
        if(currentState == FloodState.Rising)
        {
            FillUpFlood();
        }
        else if(currentState == FloodState.Lowering)
        {
            LowerFlood();
        }
    }

    public void EndMission()
    {
        currentState = FloodState.Idle;
        Destroy(floodObject);
    }

    public void FailMission()
    {
        currentState= FloodState.Idle;
        Destroy(floodObject);
    }

    public void SpawnFlood()
    {
        floodObject = Instantiate(FloodAsset, FloodTransform.position, FloodTransform.rotation);
        startPos = FloodTransform.position;
        endPos = startPos + Vector3.up * riseHeight;     
    }

    public void FillUpFlood()
    {
        
        elapsedTime += Time.deltaTime;
        //목표 시간에 비해 현재 얼마나 시간이 지났는지를 0~1 사이의 진행률로 나타내는 코드 
        float t = Mathf.Clamp01(elapsedTime / riseDuration);
        floodObject.transform.position = Vector3.Lerp(startPos, endPos, t);

        if(t >= 1f)
        {
            currentState = FloodState.Waiting;
        }
    }

    public void LowerFlood()
    {

    }

}
