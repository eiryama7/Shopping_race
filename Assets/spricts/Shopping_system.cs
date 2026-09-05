using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Shopping_system : MonoBehaviour
{
    [Header("商品を選択")]
    public goodslist goods;
    Cart_moving cart;
    [SerializeField] private int unitPrice = 100;
    static public bool canbuy = false;
    [SerializeField] TextMeshProUGUI itemtext;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public enum goodslist
    {
        fruit,bread,Frozen,Drink,Snack,Milk
    }
    private void OnTriggerEnter(Collider other)
    {
        if (cart == null)
        {
            cart = other.gameObject.GetComponent<Cart_moving>();
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (cart == null)
        {
            return;
        }

        Debug.Log(other.gameObject.name + " 商品 " + goods);
        itemtext.text = goods.ToString();

        cart.lefttime += Time.deltaTime;

        if (cart.lefttime >= 1f)
        {
            canbuy = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (cart == null)
        {
            return;
        }

        cart.lefttime = 0f;
        canbuy = false;
        cart = null;
        itemtext.text = "";
    }
    public static int GetUnitPrice(goodslist goods)
    {
        switch (goods)
        {
            case goodslist.fruit:
                return 150;

            case goodslist.bread:
                return 200;

            case goodslist.Frozen:
                return 500;

            case goodslist.Drink:
                return 120;

            case goodslist.Snack:
                return 100;

            case goodslist.Milk:
                return 250;

            default:
                return 0;
        }
    }

    public void Buy_item()
    {
        if (cart == null)
        {
            Debug.LogError("cartが取得できていません");
            return;
        }

        string itemName = goods.ToString();
        int unitPrice = GetUnitPrice(goods);

        if (cart.shoppingList.TryGetValue(
                itemName,
                out ShoppingItem item
            ))
        {
            if (item == null)
            {
                cart.shoppingList[itemName] =
                    new ShoppingItem(1, unitPrice);
            }
            else
            {
                item.quantity++;
            }
        }
        else
        {
            cart.shoppingList.Add(
                itemName,
                new ShoppingItem(1, unitPrice)
            );
        }
    }
}
