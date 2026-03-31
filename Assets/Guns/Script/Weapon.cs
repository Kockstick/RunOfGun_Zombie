using UnityEngine;

public abstract class Weapon : MonoBehaviour
{
    public string name;
    [HideInInspector] public int index = 0;

    private Entity _parent;
    public Entity parent
    {
        get
        {
            return _parent;
        }
        set
        {
            _parent = value;

            parent.LArm.parent = LArm;
            parent.LArm.position = LArm.position;
            parent.LArm.rotation = LArm.rotation;

            parent.RArm.parent = RArm;
            parent.RArm.position = RArm.position;
            parent.RArm.rotation = RArm.rotation;
        }
    }

    [SerializeField] protected int damage; //Урон
    [SerializeField] protected float reload; //Время перезарядки оружия
    [SerializeField] protected float spread; //Разброс
    [SerializeField] protected float spreadInMove;

    [SerializeField] public bool isAutomatic; //Автоматическая ли стрельба
    [SerializeField] protected float fireRate; //Скорость стрельбы (выстрелов в секунду)
    protected float lastShootTime;

    [SerializeField] protected int maxAmmo; //Количество патрон в обойме
    [SerializeField] protected int clipCount; //Количество обойм
    protected int ammo;

    private int _currentAmmo;
    public int currentAmmo
    {
        get
        {
            return _currentAmmo;
        }
        protected set
        {
            _currentAmmo = value;

            if (ammoListener != null)
                ammoListener.OnChancgeAmmo(currentAmmo, ammo);

            if (currentAmmo <= 0)
                Reload();
        }
    }

    public float speedMove;
    protected bool isReloading;

    [SerializeField] public LayerMask layerMask;
    [SerializeField] protected Transform burrel;
    [SerializeField] protected GameObject fireEffect;

    [SerializeField] protected Transform LArm;
    [SerializeField] protected Transform RArm;

    protected Animator animator;

    [SerializeField] protected Trace trace;
    [SerializeField] protected GameObject bloodEffect;

    public AmmoUI ammoListener;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ammo = maxAmmo * clipCount;
        Reload();
    }

    public abstract void Shoot();

    public void Reload()
    {
        if (isReloading || ammo <= 0 || currentAmmo == maxAmmo)
            return;

        isReloading = true;

        if (ammoListener != null)
            ammoListener.isReloading = true;

        try
        {
            Invoke("FinishReload", reload);
        }
        catch { }
    }

    private void FinishReload()
    {
        int ammoToAdd = 0;

        if (ammo > maxAmmo)
            ammoToAdd = maxAmmo - currentAmmo;
        else
            ammoToAdd = ammo;

        currentAmmo += ammoToAdd;
        ammo -= ammoToAdd;

        isReloading = false;

        if (ammoListener != null)
        {
            ammoListener.OnChancgeAmmo(currentAmmo, ammo);
            ammoListener.isReloading = false;
        }
    }

    public int GetDamage() =>
        damage;
}
