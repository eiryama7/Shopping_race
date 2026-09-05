using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

public class ShoppingMissionManager : MonoBehaviour
{
    [Header("カート")]
    [SerializeField] private Cart_moving cart;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI missionText;
    [SerializeField] private TextMeshProUGUI resultText;

    [Header("ゴール演出")]
    [SerializeField] private ParticleSystem goalParticle;

    [Header("ランダム生成設定")]
    [SerializeField] private int targetCategoryCount = 3;
    [SerializeField] private int minQuantity = 1;
    [SerializeField] private int maxQuantity = 3;
    
    public static int idealTotalPrice;

    private bool isGoal = false;

    private float time;
    [SerializeField] TextMeshProUGUI timeText;
    // ゴール判定用のフラグ
    public bool isGoalCleared = false;

    // 必要な商品名と個数
    private Dictionary<string, int> targetItems =
        new Dictionary<string, int>();

    private void Start()
    {
        GenerateMission();
    }

    private void Update()
    {
        if (isGoalCleared == false)
        {
            time += Time.deltaTime;
            timeText.text = time.ToString("0.00");
        }
    }

    /// <summary>
    /// 買う物をランダムに決定する
    /// </summary>
    public void GenerateMission()
    {
        isGoalCleared = false;
        targetItems.Clear();
        idealTotalPrice = 0;

        Shopping_system.goodslist[] goodsValues =
            (Shopping_system.goodslist[])Enum.GetValues(
                typeof(Shopping_system.goodslist)
            );

        List<Shopping_system.goodslist> candidates =
            new List<Shopping_system.goodslist>(goodsValues);

        // ランダムに並べ替える
        for (int i = candidates.Count - 1; i > 0; i--)
        {
            int randomIndex = UnityEngine.Random.Range(0, i + 1);

            Shopping_system.goodslist temp = candidates[i];
            candidates[i] = candidates[randomIndex];
            candidates[randomIndex] = temp;
        }

        int categoryCount =
            Mathf.Min(targetCategoryCount, candidates.Count);

        for (int i = 0; i < categoryCount; i++)
        {
            Shopping_system.goodslist selectedGoods = candidates[i];

            string itemName = selectedGoods.ToString();

            int quantity = UnityEngine.Random.Range(
                minQuantity,
                maxQuantity + 1
            );

            targetItems.Add(itemName, quantity);

            // ジャンル価格 × 必要個数
            int unitPrice =
                Shopping_system.GetUnitPrice(selectedGoods);

            idealTotalPrice += unitPrice * quantity;
        }

        if (resultText != null)
        {
            resultText.text = "";
        }

        RefreshMissionText();
    }

    /// <summary>
    /// 現在の購入状況を表示する
    /// </summary>
    public void RefreshMissionText()
    {
        if (missionText == null)
        {
            return;
        }

        StringBuilder sb = new StringBuilder();

        sb.AppendLine("買う物");

        foreach (var target in targetItems)
        {
            int currentQuantity = 0;

            if (cart != null &&
                cart.shoppingList != null &&
                cart.shoppingList.TryGetValue(
                    target.Key,
                    out ShoppingItem item
                ) &&
                item != null)
            {
                currentQuantity = item.quantity;
            }

            sb.AppendLine(
                $"{target.Key}：{currentQuantity} / {target.Value}個"
            );
        }

        sb.AppendLine();
        sb.AppendLine($"予定金額：{idealTotalPrice}円");

        missionText.text = sb.ToString();
    }

    /// <summary>
    /// 必要な商品がすべてそろっているか確認する
    /// </summary>
    public bool HasAllTargetItems()
    {
        if (cart == null)
        {
            Debug.LogError(
                "ShoppingMissionManagerにCart_movingが設定されていません"
            );

            return false;
        }

        if (cart.shoppingList == null)
        {
            return false;
        }

        foreach (var target in targetItems)
        {
            if (!cart.shoppingList.TryGetValue(
                    target.Key,
                    out ShoppingItem item
                ))
            {
                // 必要なジャンルがカートにない
                return false;
            }

            if (item == null)
            {
                return false;
            }

            if (item.quantity < target.Value)
            {
                // 必要個数に達していない
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// ゴールに入ったときに実行する
    /// </summary>
    public void TryCompleteMission()
    {
        if (isGoalCleared)
        {
            return;
        }

        RefreshMissionText();

        if (HasAllTargetItems())
        {
            isGoalCleared = true;

            Debug.Log("買い物成功！ゴールクリア");

            if (goalParticle != null)
            {
                goalParticle.Play();
            }

            if (resultText != null)
            {
                resultText.text = "買い物成功！";
            }
        }
        else
        {
            Debug.Log("まだ必要な商品がそろっていません");

            if (resultText != null)
            {
                resultText.text = "必要な商品がまだそろっていません";
            }
        }
    }
}