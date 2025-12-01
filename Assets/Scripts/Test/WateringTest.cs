using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEditor;
using UnityEngine;

public class WateringTest : MonoBehaviour
{
    static readonly int AnimMul = Animator.StringToHash("AnimMul");
    private static readonly int Water = Animator.StringToHash("Water");
    private static readonly int Idle = Animator.StringToHash("Idle");
    [SerializeField] Transform target;
    [SerializeField] TestBottle targetBottle;
    TestBottle selfbottle;
    [SerializeField] Animator animator;
    [SerializeField,Header("每一节水的倒水用时")] float waterTime;
    [SerializeField] float moveToTargetTime;
    [SerializeField, Header("移动到目标后等待开始倒水时间")] float waitTimeStartWater;
    [SerializeField,Header("每倒一节水向上移动高度")] float moveYHeight;
    [SerializeField] int fromBottleWaterCount = 1;
    [SerializeField,Header("倒水完成后原地等待时间后返回原始坐标")] float waitTimeOnCompleteWater;
    //[SerializeField,Header("第几节开始，索引从上往下")] int startWaterIndex=0;
    [SerializeField,Header("移动到目标点曲线")] Ease moveToTargetEase = Ease.InOutBack;
    [SerializeField,Header("向上抬瓶子曲线")] Ease moveYEase = Ease.InOutBack;
    Vector3 originalPos;
    bool canStartNextWater;
    void Awake()
    {
        originalPos = transform.position;
        canStartNextWater = true;
        selfbottle=GetComponent<TestBottle>();
        selfbottle.Init();
    }

    void OnGUI()
    {
        if (GUI.Button(new Rect(100, 100, 300, 50), "向目标瓶子倒水"))
        {
            Pouring(fromBottleWaterCount);
        }
    }
    async UniTaskVoid StartTestWater(int waterCount)
    {
        //动画流程
        //1.移动到倒水目标点并将动画播放到对应开始倒水进度
        //2.开始倒水，水柱逐渐落下，瓶子继续播放目标动画到指定帧数（倒水多少节）
        //3.如需继续倒水水瓶需向上提升高度以匹配倾斜
        if(!canStartNextWater) return;
        canStartNextWater = false;
        animator.SetTrigger(Water);
        animator.speed = ((4-selfbottle.waterCount)+1)/moveToTargetTime;
        Vector3 targetPos = target.position;
        //根据倒水索引播放动画的不同旋转值时需要对应将瓶子向上抬高
        targetPos.y += moveYHeight*(4-selfbottle.waterCount);
        transform.DOMove(targetPos, moveToTargetTime).SetEase(moveToTargetEase).onComplete+= async () =>
        {
            animator.speed = 0;
            
            //TODO:水柱显示(等待水柱低端到达上升点位置后再进行水上升)
            targetBottle.AddWater(waterCount,waterTime);
            await UniTask.Delay((int)(waitTimeStartWater*1000));
            animator.speed = waterCount/(waterTime * waterCount);
            var tween=transform.DOMoveY(transform.position.y + moveYHeight*waterCount, waterTime * waterCount);
            tween.SetEase(moveYEase);
            tween.onComplete+= async () =>
            {
                animator.speed = 0;
                await UniTask.Delay((int)(waitTimeOnCompleteWater*1000));
                //移动到原位
                //动画反向模仿旋转
                animator.SetFloat(AnimMul,-1f);
                animator.speed=((4-selfbottle.waterCount)+1+waterCount)/moveToTargetTime;
                transform.DOMove(originalPos, moveToTargetTime).onComplete+= () =>
                {
                    selfbottle.waterCount -= waterCount;
                    if (selfbottle.waterCount < waterCount)
                    {
                        Debug.Log("不足下一次倒水，重置");
                        selfbottle.waterCount = 4;
                        selfbottle.Init();
                    }
                };
                transform.DORotate(Vector3.zero, moveToTargetTime).onComplete+= () =>
                {
                    animator.SetFloat(AnimMul,1f);
                    animator.SetTrigger(Idle);
                    canStartNextWater = true;
                };
            };
        };
    }

    void Pouring(int waterCount)
    {
        StartTestWater(waterCount);
    }
    
    
}
