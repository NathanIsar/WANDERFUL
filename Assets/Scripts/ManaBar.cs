using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ManaBar : MonoBehaviour
{
    [Header("Mana Settings")]
    [SerializeField] private float manaMax = 100f;
    [SerializeField] private float manaActuelle = 100f;
    [SerializeField] private float vitesseRecharge = 10f;
    private bool isRechargeBlocked = false;

    [Header("UI")]
    [SerializeField] private Slider manaSlider;

    public static ManaBar Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Debug.LogWarning("Plusieurs instances de ManaBar détectées !");
        }

        if (manaSlider == null)
        {
            manaSlider = GetComponent<Slider>();
        }

        manaActuelle = manaMax;
        if (manaSlider != null)
        {
            manaSlider.maxValue = manaMax;
            UpdateManaBar();
        }
    }

    private void Update()
    {
        if (manaActuelle < manaMax &&!isRechargeBlocked)
        {
            manaActuelle += vitesseRecharge * Time.deltaTime;
            manaActuelle = Mathf.Clamp(manaActuelle, 0f, manaMax);
            UpdateManaBar();
        }
    }

    public bool HasEnoughMana(float cost)
    {
        return manaActuelle >= cost;
    }

    public void SetRechargeBlocked(bool blocked)
    {
        isRechargeBlocked = blocked;
    }

    public bool TryUseMana(float cost)
    {
        if (manaActuelle >= cost)
        {
            manaActuelle -= cost;
            manaActuelle = Mathf.Max(0f, manaActuelle);
            UpdateManaBar();
            Debug.Log($"Mana utilisée : {cost}. Mana restante : {manaActuelle:F1}/{manaMax}");
            return true;
        }
        else
        {
            Debug.Log($"Pas assez de mana ! Requis: {cost}, Disponible: {manaActuelle:F1}");
            return false;
        }
    }

    public float GetCurrentMana()
    {
        return manaActuelle;
    }

    public float GetManaPercentage()
    {
        return manaActuelle / manaMax;
    }

    private void UpdateManaBar()
    {
        if (manaSlider != null)
        {
            manaSlider.value = manaActuelle;
        }
    }

    public void ResetManaBar()
    {
        manaActuelle = manaMax;
        UpdateManaBar();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}