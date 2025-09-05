using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public partial class PlayerManager : MonoBehaviour
{
    public Rigidbody rb;
    public CharacterController characterController;
    private PlayerControls playerControls;
    private PlayerSounds sounds;
    private Coroutine sprint;
    public Animator leftAnimator;
    public Animator rightAnimator;
    public TMP_Text leftPreviewText;
    public TMP_Text rightPreviewText;
    public GameObject weaponStats;
    public GameObject endGUI;
    public TMP_Text healthText;

    public List<string> collectedItems = new();
    public List<PassiveItem> passiveItems = new();
    public Weapon currentWeapon;
    public bool canMove = true;
    public int maxWeapons = 2;

    public const float maxHealth = 5f;
    private float _health;

    public float health
    {
        get => _health;
        set
        {
            if (isInvincible && _health - value > 0) return;

            float before = _health;

            _health = value; 
            healthText.text = value.ToString();

            if (_health <= 0)
            {
                Die();
            }
            else
            {
                DamageTaken?.Invoke(before, value, this);
            }
        }
    }

    public Dictionary<AmmoType, int> ammo = new();
    public List<Weapon> weapons = new();

    private Vector2 input;
    public float vertVelocity = 0f;
    public bool sliding = false;
    public bool reloading = false;
    public bool isInvincible = false;
    public bool onTerminal = false;
    public float slowedBy = 0f;
    public float coyoteSeconds = 0f;

    public float moveSpeed = 1.5f;
    public float gravity = -9.81f;
    public float jumpHeight = 1f;
    public float oxygen = 100f;

    private bool leftWeaponMovingDown = true;
    private GameObject leftWeapon;
    private GameObject rightWeapon;
    private float weaponUpperY;
    private const float weaponLowerY = -0.5f;

    private Coroutine oxygenRestore;
    private Coroutine oxygenDeplete;

    public Vector3 SlidingModifier => sliding && vertVelocity < 0 ? new Vector3(1.5f, 3f, 1.5f) : Vector3.one;

    private void Awake()
    {
        Instances.Player = gameObject;
        Instances.LeftAnimator = leftAnimator;
        Instances.RightAnimator = rightAnimator;
        Instances.AudioSource = GetComponent<AudioSource>();
        Instances.Hitmarker = GameObject.Find("Hitmarker").GetComponent<SpriteRenderer>();
        Instances.HitmarkerSprite = Instances.Hitmarker.sprite;
        Instances.DeadHitmarkerSprite = Resources.Load<Sprite>("Sprites/Crosshairs/Hitmarkers/hitmarker2");
        Instances.Crosshair = GameObject.Find("Crosshair").GetComponent<SpriteRenderer>();
        Instances.PlayerManager = this;
        Instances.LeftPreviewText = leftPreviewText;
        Instances.RightPreviewText = rightPreviewText;
        Instances.WeaponStats = weaponStats;
        Instances.HealthText = healthText;
        
        playerControls = new PlayerControls();
        rb = GetComponent<Rigidbody>();
        characterController = GetComponent<CharacterController>();
        sounds = GetComponent<PlayerSounds>();
        health = maxHealth;
        rb.detectCollisions = false;
        endGUI.SetActive(false);

        playerControls.Player.Jump.performed += _ => Jump();
        playerControls.Player.Sprint.performed += _ => { sprint = StartCoroutine(Sprint()); };
        playerControls.Player.Sprint.canceled += _ => CancelSprint();
        playerControls.Player.LeftShoot.performed += _ => LeftShoot();
        playerControls.Player.LeftShoot.canceled += _ => { currentWeapon?.StopFire(); };
        playerControls.Player.RightShoot.performed += _ => RightShoot();
        playerControls.Player.Reload.performed += _ => { if (currentWeapon != null) ReloadWeapon(); };
        playerControls.Player.SwitchWeapon.performed += _ => { if (currentWeapon != null) RotateWeapon(); };
        playerControls.Player.Throw.performed += _ => currentWeapon?.Throw(Instances.CameraTransform);
        playerControls.Player.Slide.performed += _ => TryBHop();
        playerControls.Player.Interact.performed += _ => Interact();
    }

    private void Start()
    {
        foreach (var type in Enum.GetValues(typeof(AmmoType)))
        {
            ammo[(AmmoType) type] = 0;
        }

        leftWeapon = GameObject.Find("LeftWeapon");
        rightWeapon = GameObject.Find("RightWeapon");
        weaponUpperY = rightWeapon.transform.localPosition.y;

        StartCoroutine(HealthDecreaseCoroutine());
    }

    private void Update()
    {
        if (characterController.isGrounded)
        {
            coyoteSeconds = 0f;
        }
        else
        {
            coyoteSeconds += Time.deltaTime;
        }
    }

    private void LeftShoot()
    {
        if (currentWeapon == null || !currentWeapon.CanShoot || reloading) return;
        if (currentWeapon is DualWeapon { LeftAmmo: 0 }) return;
        if (currentWeapon is not DualWeapon && currentWeapon.Ammo == 0) return;

        currentWeapon.Fire(Instances.CameraTransform);
        currentWeapon.RefreshAmmo();

        ShotFired?.Invoke(currentWeapon, HandType.Left, this);
    }

    private void RightShoot()
    {
        if (currentWeapon == null || !currentWeapon.CanShoot || reloading) return;
        if (currentWeapon is not DualWeapon dual || dual.RightAmmo == 0) return;

        currentWeapon.SecondFire(Instances.CameraTransform);
        currentWeapon.RefreshAmmo();

        ShotFired?.Invoke(currentWeapon, HandType.Right, this);
    }

    public IEnumerator LoadHitmarker(float seconds = 0.15f)
    {
        Instances.Hitmarker.enabled = true;
        yield return new WaitForSeconds(seconds);
        Instances.Hitmarker.enabled = false;
    }

    public IEnumerator LoadHitmarker(Sprite temp, float seconds = 0.15f)
    {
        Instances.Hitmarker.enabled = true;
        Instances.Hitmarker.sprite = temp;
        yield return new WaitForSeconds(seconds);
        Instances.Hitmarker.sprite = Instances.HitmarkerSprite;
        Instances.Hitmarker.enabled = false;
    }

    private void CancelSprint()
    {
        if (sprint != null)
        {
            StopCoroutine(sprint);
            sprint = null;
        }
        moveSpeed = 5.0f;
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    private void FixedUpdate()
    {
        input = canMove ? playerControls.Player.Move.ReadValue<Vector2>() : Vector2.zero;
        Vector3 forward = Instances.CameraTransform.forward;
        Vector3 right = Instances.CameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * input.y + right * input.x;
        Vector3 horizontalMove = direction * moveSpeed;

        if (characterController.isGrounded && vertVelocity < 0f)
        {
            vertVelocity = -1f;
        }
        else
        {
            vertVelocity += gravity * Time.deltaTime;
        }

        Vector3 move = horizontalMove;

        if (characterController.velocity.magnitude > 0 && Vector3.Dot(characterController.velocity.normalized, transform.forward) > 0.7f)
        {
            move.Scale(SlidingModifier);
        }

        move.y = vertVelocity;

        move.x *= 1 - slowedBy;
        move.y *= 1 - slowedBy / 2;

        characterController.Move(move * Time.deltaTime);

        if (characterController.isGrounded)
        {
            sliding = false;
        }

        if (!reloading)
        {
            if (input != Vector2.zero)
            {
                if (currentWeapon == null)
                {
                    ResetWeaponPositions();
                }
                else
                {
                    float leftDirection = leftWeaponMovingDown ? -1f : 1f;
                    float speed = sprint == null ? 0.2f : 0.3f;

                    if (leftWeaponMovingDown && Math.Abs(leftWeapon.transform.localPosition.y - weaponLowerY) < 0.01)
                    {
                        leftWeaponMovingDown = false;
                    }
                    else if (!leftWeaponMovingDown && Math.Abs(leftWeapon.transform.localPosition.y - weaponUpperY) < 0.01)
                    {
                        leftWeaponMovingDown = true;
                    }

                    if (currentWeapon is DualWeapon && !Instances.LeftAnimator.IsIdle())
                    {
                        SetY(leftWeapon.transform, weaponUpperY);
                    }
                    else
                    {
                        SetY(leftWeapon.transform, leftWeapon.transform.localPosition.y + leftDirection * speed * Time.deltaTime);
                        SetY(leftWeapon.transform, Mathf.Clamp(leftWeapon.transform.localPosition.y, weaponLowerY, weaponUpperY));
                    }

                    if (!Instances.RightAnimator.IsIdle())
                    {
                        SetY(rightWeapon.transform, weaponUpperY);
                    }
                    else
                    {
                        SetY(rightWeapon.transform, rightWeapon.transform.localPosition.y - leftDirection * speed * Time.deltaTime);
                        SetY(rightWeapon.transform, Mathf.Clamp(rightWeapon.transform.localPosition.y, weaponLowerY, weaponUpperY));
                    }
                }
            }
            else
            {
                ResetWeaponPositions();
            }
        }

        if (Physics.Raycast(Instances.CameraTransform.position, Instances.CameraTransform.forward, out RaycastHit hit, 2 /* TODO */))
        {
            Interactable interactable = hit.transform.gameObject.GetComponent<Interactable>();
            if (interactable != null)
            {
                Instances.InteractText.text = interactable.interactText;

                if (interactable is WeaponPickup pickup)
                {
                    Weapon weapon = pickup.grabbedWeapon;
                    StatsAttribute stats = weapon.GetType().GetCustomAttribute<StatsAttribute>()
                                           ?? weapon.GetSingleType().GetCustomAttribute<StatsAttribute>();

                    Instances.WeaponStats.SetActive(true);
                    Instances.LeftPreviewText.text = currentWeapon?.GetPreview();
                    Instances.RightPreviewText.text = weapon.GetPreview();
                }
                else
                {
                    Instances.WeaponStats.SetActive(false);
                }
            }
            else
            {
                Instances.InteractText.text = string.Empty;
                Instances.WeaponStats.SetActive(false);
            }
        }
        else
        {
            Instances.InteractText.text = string.Empty;
            Instances.WeaponStats.SetActive(false);
        }
    }

    private static void SetY(Transform theTransform, float y)
    {
        Vector3 newPos = theTransform.localPosition;
        newPos.y = y;
        theTransform.localPosition = newPos;
    }

    public void ResetWeaponPositions()
    {
        SetY(leftWeapon.transform, weaponUpperY);
        SetY(rightWeapon.transform, weaponUpperY);
    }

    private void Jump()
    {
        if ((characterController.isGrounded || coyoteSeconds < 0.15f) && canMove)
        {
            vertVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void TryBHop()
    {
        if (!characterController.isGrounded && vertVelocity < -1 && canMove)
        {
            sliding = true;
        }
    }

    private IEnumerator Sprint()
    {
        if (characterController.isGrounded && canMove)
        {
            moveSpeed += 2f;
            yield return new WaitForSeconds(2);
            moveSpeed += 2f;
            yield return new WaitForSeconds(1.5f);
            moveSpeed += 1f;
            yield return new WaitForSeconds(0.5f);
            moveSpeed += 1f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerTriggerable terrain = other.gameObject.GetComponent<PlayerTriggerable>();
        ItemPickup item = other.gameObject.GetComponent<ItemPickup>();

        if (terrain != null)
        {
            terrain.TriggerEnter(this);
        }

        if (item != null && item.onPickup(this))
        {
            Instances.AudioSource.PlayOneShot(item.pickupSound);
            Destroy(other.gameObject);
        }
    }

    private void OnTriggerStay(Collider other)
    {
        PlayerTriggerable terrain = other.gameObject.GetComponent<PlayerTriggerable>();

        if (terrain != null)
        {
            terrain.TriggerStay(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerTriggerable terrain = other.gameObject.GetComponent<PlayerTriggerable>();

        if (terrain != null)
        {
            terrain.TriggerExit(this);
        }
    }

    public bool GiveWeapon(Weapon weapon)
    {
        // TODO condizioni per cui l'arma non sparisce dalla mappa?

        if (currentWeapon?.GetType() == weapon.GetType() && currentWeapon?.GetDualType() != null) // arma non dual già in mano?
        {
            currentWeapon = (Weapon)Activator.CreateInstance(currentWeapon.GetDualType(), currentWeapon.Ammo);
            currentWeapon.RefreshVisuals();
            return true;
        }

        int index = weapons.FindIndex(w => w.GetSingleType() == weapon.GetType());
        if (index != -1) // arma singola nell'inventario?
        {
            Weapon newWeapon = weapons[index];

            if (newWeapon.GetDualType() != null)
            {
                weapons[index] = (Weapon)Activator.CreateInstance(newWeapon.GetDualType(), newWeapon.Ammo);
                return true;
            }

            Debug.Log("+ ammo");
            ammo[weapon.AmmoType()] += ((Weapon)Activator.CreateInstance(weapon.GetType())).MaxAmmo;
            currentWeapon?.RefreshVisuals();
            return true;
        }

        if (currentWeapon?.GetType() == weapon.GetType() || currentWeapon?.GetSingleType() == weapon.GetType())
        {
            Debug.Log("+ ammo");
            ammo[weapon.AmmoType()] += ((Weapon)Activator.CreateInstance(weapon.GetType())).MaxAmmo;
            currentWeapon?.RefreshVisuals();
            return true;
        }
        
        if (weapons.Count == maxWeapons - 1)
        {
            if (currentWeapon is DualWeapon dual)
            {
                DropWeapon((Weapon)Activator.CreateInstance(dual.GetSingleType(), dual.LeftAmmo), Vector3.left * 0.5f);
                DropWeapon((Weapon)Activator.CreateInstance(dual.GetSingleType(), dual.RightAmmo), Vector3.right * 0.5f);
            }
            else
            {
                DropWeapon(currentWeapon, Vector3.zero);
            }

            currentWeapon = null;
        }

        if (currentWeapon == null) // niente in mano?
        {
            currentWeapon = weapon;
            currentWeapon.RefreshVisuals();
        }
        else
        {
            weapons.Add(weapon);
        }
        return true;
    }

    private void DropWeapon(Weapon weapon, Vector3 offset)
    {
        GameObject weaponObject = Instantiate(Resources.Load<GameObject>("Prefabs/WeaponPickup"), transform.position + offset, Quaternion.identity);
        WeaponPickup pickup = weaponObject.GetComponent<WeaponPickup>();
        pickup.grabbedWeapon = weapon;
        pickup.isDropped = true;
        weaponObject.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>($"Sprites/Weapons/{weapon.GetType().Name.ToLower()}");
    }

    private void RotateWeapon()
    {
        if (weapons.Count == 0 || reloading) return;

        Weapon newInHand = weapons[0];
        weapons.Remove(newInHand);
        weapons.Add(currentWeapon);
        currentWeapon = newInHand;
        currentWeapon.RefreshVisuals();

        // TODO animazioni ammodino per swap-in/swap-out. il codice c'è

        Debug.Log($"switch {currentWeapon.GetType().Name}");
    }

    public void ReloadWeapon(bool lower = true, bool keepShooting = false)
    {
        if (reloading) return;

        if (currentWeapon is not DualWeapon)
        {
            if (currentWeapon.MaxAmmo == currentWeapon.Ammo || currentWeapon == null || ammo[currentWeapon.AmmoType()] == 0) return;

            sounds.Play(currentWeapon, SoundType.Reload);
            Animations.Play(currentWeapon, WeaponAnimation.Reload, HandType.Right);

            StartCoroutine(ReloadCoroutine());
        }
        else
        {
            StartCoroutine(ReloadDualCoroutine(lower, keepShooting));
        }
    }

    private IEnumerator ReloadCoroutine()
    {
        reloading = true;

        int ammoNeeded = currentWeapon.MaxAmmo - currentWeapon.Ammo;
        int ammoTaken = Math.Min(ammoNeeded, ammo[currentWeapon.AmmoType()]);

        ammo[currentWeapon.AmmoType()] -= ammoTaken;

        currentWeapon.Ammo += ammoTaken;

        if (ammoTaken > 0)
        {
            currentWeapon.Reload();
        }

        float waitTime = Instances.RightAnimator.RemainingAnimationTime();
        if (currentWeapon is AssaultRifle)
        {
            waitTime = 1.6f;
        }

        yield return new WaitForSeconds(waitTime);

        reloading = false;
        currentWeapon.RefreshAmmo();
    }

    private IEnumerator ReloadDualCoroutine(bool lower, bool keepShooting)
    {
        DualWeapon dual = (DualWeapon)currentWeapon;

        if (!keepShooting) reloading = true;
        
        if (ammo[currentWeapon.AmmoType()] > 0 && !dual.ReloadingLeft)
        {
            yield return StartCoroutine(ReloadLeft(dual, lower));
        }

        // my beloved.
        yield return new WaitUntil(() => Instances.LeftAnimator.IsIdle());

        if (ammo[currentWeapon.AmmoType()] > 0 && !dual.ReloadingRight)
        {
            yield return StartCoroutine(ReloadRight(dual, lower));
        }

        reloading = false;
    }

    public IEnumerator ReloadLeft(DualWeapon dual, bool lower)
    {
        int neededLeftAmmo = dual.MaxAmmo - dual.LeftAmmo;
        bool reloadLeft = neededLeftAmmo > 0;

        if (!reloadLeft) yield break;

        sounds.Play(currentWeapon, SoundType.Reload);
        Animations.Play(currentWeapon, WeaponAnimation.Reload, HandType.Left);

        if (lower) yield return StartCoroutine(MoveWeaponY(Instances.RightAnimator, true));

        yield return new WaitForSeconds(Instances.LeftAnimator.RemainingAnimationTime());
        yield return new WaitUntil(() => Instances.LeftAnimator.IsIdle());

        if (lower) yield return StartCoroutine(MoveWeaponY(Instances.RightAnimator, false));

        int ammoTaken = Math.Min(neededLeftAmmo, ammo[currentWeapon.AmmoType()]);

        ammo[currentWeapon.AmmoType()] -= ammoTaken;

        dual.LeftAmmo += ammoTaken;
        currentWeapon.Reload();
        currentWeapon.RefreshAmmo();
    }

    public IEnumerator ReloadRight(DualWeapon dual, bool lower)
    {
        int neededRightAmmo = dual.MaxAmmo - dual.RightAmmo;
        bool reloadRight = neededRightAmmo > 0;

        if (!reloadRight) yield break;

        sounds.Play(currentWeapon, SoundType.Reload);
        Animations.Play(currentWeapon, WeaponAnimation.Reload, HandType.Right);

        if (lower) yield return StartCoroutine(MoveWeaponY(Instances.LeftAnimator, true));

        yield return new WaitForSeconds(Instances.RightAnimator.RemainingAnimationTime());
        yield return new WaitUntil(() => Instances.RightAnimator.IsIdle());

        if (lower) yield return StartCoroutine(MoveWeaponY(Instances.LeftAnimator, false));

        int ammoTaken = Math.Min(neededRightAmmo, ammo[currentWeapon.AmmoType()]);

        ammo[currentWeapon.AmmoType()] -= ammoTaken;

        dual.RightAmmo += ammoTaken;
        currentWeapon.Reload();
        currentWeapon.RefreshAmmo();
    }

    private static IEnumerator MoveWeaponY(Animator animator, bool moveDown)
    {
        float duration = 0.5f;
        float elapsed = 0f;

        Transform weaponTransform = animator.transform;
        Vector3 startPos = weaponTransform.localPosition;
        Vector3 endPos = startPos + (moveDown ? Vector3.down : Vector3.up);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Debug.Log(Vector3.Lerp(startPos, endPos, t));
            weaponTransform.localPosition = Vector3.Lerp(startPos, endPos, t);
            yield return null;
        }

        weaponTransform.localPosition = endPos;
    }

    private IEnumerator HealthDecreaseCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.1f);

            if (health > 200.0f)
            {
                health = Math.Max(200, health - 1); // evita di scendere a valori come 199.8
                Debug.Log(health);
            }
        }
    }
    
    private void Interact()
    {
        if (Physics.Raycast(Instances.CameraTransform.position, Instances.CameraTransform.forward, out RaycastHit hit, 2 /* TODO */))
        {
            Interactable interactable = hit.transform.gameObject.GetComponent<Interactable>();
            if (interactable != null)
            {
                foreach (UnityItem item in interactable.ItemsNeeded)
                {
                    if (!collectedItems.Contains(item.ToGameItem()))
                    {
                        interactable.FailInteract();
                        return;
                    }
                }

                if (interactable is TerminalInteraction && onTerminal)
                {
                    return;
                }
                interactable.Interact();
            }
        }
    }

    public void RestoreOxygen()
    {
        oxygenRestore = StartCoroutine(RestoreOxygenCoroutine());

        if (oxygenDeplete != null)
        {
            StopCoroutine(oxygenDeplete);
        }
    }

    private IEnumerator RestoreOxygenCoroutine()
    {
        while (oxygen < 100f)
        {
            yield return new WaitForSeconds(0.1f);
            oxygen += 1f;
        }

        oxygen = 100f; // evita >100
    }

    public void DepleteOxygen()
    {
        oxygenDeplete = StartCoroutine(DepleteOxygenCoroutine());

        if (oxygenRestore != null)
        {
            StopCoroutine(oxygenRestore);
        }
    }

    private IEnumerator DepleteOxygenCoroutine()
    {
        while (oxygen > 0f)
        {
            yield return new WaitForSeconds(0.05f);
            oxygen -= 1f;
        }

        Die();
    }

    public void ChangeScene(string sceneName)
    {
        StartCoroutine(SwitchScenes(sceneName));
    }

    private IEnumerator SwitchScenes(string sceneName)
    {
        List<string> items = new(collectedItems);
        Weapon weapon = currentWeapon;
        List<Weapon> oldWeapons = new(weapons);
        Scene previous = SceneManager.GetActiveScene();
        AsyncOperation loadOp = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        yield return loadOp;
        Scene scene = SceneManager.GetSceneByName(sceneName);
        SceneManager.SetActiveScene(scene);
        PlayerManager newPlayer = scene.GetRootGameObjects().First(go => go.ToManager() != null).ToManager();
        SceneManager.UnloadSceneAsync(previous);
        yield return new WaitForEndOfFrame();
        newPlayer.collectedItems = items;
        newPlayer.currentWeapon = weapon;
        newPlayer.weapons = oldWeapons;
        newPlayer.currentWeapon?.RefreshVisuals();
    }

    private void Die()
    {
        endGUI.SetActive(true);
        
        endGUI.transform.Find("EndText").GetComponent<TMP_Text>().text = GameManager.Run.DeathText();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        canMove = false;
    }
}