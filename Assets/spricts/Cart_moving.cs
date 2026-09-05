using System;
using System.Collections.Generic;
using System.Text;
using JetBrains.Annotations;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Cart_moving :  SerializedMonoBehaviour
{
    [SerializeField] private Rigidbody cart_rd;
    [SerializeField] private InputActionAsset moveAction;
    private InputAction _Moveaction;
    private InputAction _Attackaction;
    private InputAction _Lookaction;
    private InputAction _Buyaction;
    float time = 0;
    [SerializeField] float duration = 0.75f;
    [SerializeField] private float AngleSpeed = 10f;
    [SerializeField] private float Speed = 10f;
    [SerializeField] private float ImpulseForce = 10f;
    public float lefttime = 0;
    [DictionaryDrawerSettings( DisplayMode = DictionaryDisplayOptions.Foldout )] public Dictionary<string, ShoppingItem> shoppingList = new Dictionary<string, ShoppingItem>();
    [SerializeField] private TextMeshProUGUI shoppingListText;
    [CanBeNull] private GameObject shopping_point;
    [SerializeField] private ShoppingMissionManager missionManager;
    [SerializeField] private int NowPrice;
     private void Awake()
    {
        var map = moveAction.FindActionMap("Player");
        _Moveaction = map.FindAction("Move");
        _Attackaction = map.FindAction("Attack");
        _Lookaction = map.FindAction("Look");
        _Buyaction = map.FindAction("Buy");
        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cart_rd = this.GetComponent<Rigidbody>();
        shoppingListText.text = "なし";
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //if(_Moveaction.triggered)
        //print(cart_rd.linearVelocity.magnitude);
        {
            Vector2 input = _Moveaction.ReadValue<Vector2>();
            Vector2 Lookinput = _Lookaction.ReadValue<Vector2>();
            print(Lookinput);
            cart_rd.AddForce(transform.forward * input.y * Speed, ForceMode.Force);
            if (input.x != 0)
            {
                time += Time.deltaTime;
                time = Mathf.Clamp(time, 0, duration);
                float t = Mathf.Clamp01(time / duration);
                float Speed = Mathf.Sqrt(t);
                this.transform.rotation *= Quaternion.Euler(0, Speed * Mathf.Sign(input.x) * AngleSpeed, 0);
                print(t);
            }
            else
            {
                time = 0;
            }
            if (Lookinput.x != 0)
            {
                time += Time.deltaTime;
                time = Mathf.Clamp(time, 0, duration);
                float t = Mathf.Clamp01(time / duration);
                float Speed = Mathf.Sqrt(t);
                this.transform.rotation *= Quaternion.Euler(0, Speed * Mathf.Sign(Lookinput.x) * AngleSpeed, 0);
                print(t);
            }
            else
            {
                time = 0;
            }
        }
    }

    private void Update()
    {
        if (_Attackaction.triggered)
        {
            // Implement attack logic here
            Debug.Log("Attack action triggered!");
            cart_rd.AddForce(transform.forward * ImpulseForce, ForceMode.Impulse);
        }
        if (_Buyaction.triggered)
        {
            if (Shopping_system.canbuy == true && ShoppingMissionManager.idealTotalPrice * 2 > NowPrice)
            {
                Debug.Log("購入");

                if (shopping_point != null)
                {
                    shopping_point.SendMessage(
                        "Buy_item",
                        SendMessageOptions.DontRequireReceiver
                    );

                    UpdateShoppingList();

                    if (missionManager != null)
                    {
                        missionManager.RefreshMissionText();
                    }
                }
            }
        }
    }
    void UpdateShoppingList()
    {
        if (shoppingListText == null)
        {
            Debug.LogError(
                "shoppingListTextが設定されていません。Cart_movingのInspectorにTextMeshProUGUIを設定してください。"
            );
            return;
        }

        if (shoppingList == null || shoppingList.Count == 0)
        {
            shoppingListText.text = "なし";
            return;
        }

        StringBuilder sb = new StringBuilder();
        int grandTotal = 0;

        foreach (var pair in shoppingList)
        {
            string itemName = pair.Key;
            ShoppingItem item = pair.Value;

            if (item == null)
            {
                Debug.LogWarning($"{itemName}のShoppingItemがnullです");
                continue;
            }

            sb.AppendLine(
                $"{itemName}：{item.quantity}個、" +
                $"単価{item.unitPrice}円、" +
                $"小計{item.TotalPrice}円"
            );

            grandTotal += item.TotalPrice;
        }
        NowPrice = grandTotal;

        sb.AppendLine();
        sb.AppendLine($"合計：{grandTotal}円");

        shoppingListText.text = sb.ToString();
    }

    private void OnTriggerEnter(Collider other)
    {
        shopping_point = other.gameObject;
    }
}   

[System.Serializable]
public class ShoppingItem
{
    public int quantity;
    public int unitPrice;

    public ShoppingItem(int quantity, int unitPrice)
    {
        this.quantity = quantity;
        this.unitPrice = unitPrice;
    }

    public int TotalPrice => quantity * unitPrice;
}
