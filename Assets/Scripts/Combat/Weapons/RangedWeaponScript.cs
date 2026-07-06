using Kit.Camera;
using UnityEngine;
using Kit.Controls;
using Kit.Weapons;

public class RangedWeaponScript : WeaponScript
{
    [SerializeField]
    private float _projectileSpeed;
    [SerializeField]
    private float _projectileTorque = 1f;
    [SerializeField]
    private bool _showParabola;
    [SerializeField]
    private bool _showCursor;
    [SerializeField]
    private GameObject _projectilePrefab;
    protected GameObject ProjectilePrefab => _projectilePrefab;
    [SerializeField]
    private Sprite _throwingObjectPresenterSprite;
    public Sprite ThrowingObjectPresenterSprite => _throwingObjectPresenterSprite;

    private bool _isCurrentWeapon;

    public override void OnSetCurrent(bool isCurrentWeapon)
    {
        base.OnSetCurrent(isCurrentWeapon);

        _isCurrentWeapon = isCurrentWeapon;

        UpdateParabolaActivity();
        UpdateFiringCursor();

        if (isCurrentWeapon && ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            SetUpMousePosition();
        }
    }

    protected virtual void UpdateParabolaActivity()
    {
        ThrowDotsScript.Instance.gameObject.SetActive(_isCurrentWeapon && _showParabola);
    }

    private void SetUpMousePosition()
    {
        Vector2 playerPositionOnScreen = CameraScript.Main.Camera.WorldToScreenPoint(PlayerScript.Instance.Position());
        Vector2 mousePosition;

        if (PlayerScript.Instance.IsFlipped == false)
        {
            mousePosition = new Vector2(playerPositionOnScreen.x + 300f, playerPositionOnScreen.y + 150f);
        }
        else
        {
            mousePosition = new Vector2(playerPositionOnScreen.x - 300f, playerPositionOnScreen.y + 150f);
        }

        ControlsScript.SetMousePosition(mousePosition);
        CameraScript.Main.SnapCameraToDesiredPosition();
    }

    protected virtual Vector2 GetFireDirection()
    {
        Vector2 fireDirection = new Vector2();
        Vector2 playerPosition = PlayerScript.Instance.Position();

        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            // Where is the mouse cursor in the world?

            Vector2 mousePosition = ControlsScript.MousePosition();
            mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);

            // Setting humanoid's firePoint

            Vector2 localFirePoint = mousePosition - playerPosition;
            localFirePoint.Normalize();
            localFirePoint *= 0.3f;
            PlayerScript.Instance.FireOrThrowPoint.transform.position = playerPosition + localFirePoint;

            // Setting and storing fireDirection for future

            fireDirection = mousePosition - (Vector2)PlayerScript.Instance.FireOrThrowPoint.transform.position;
            fireDirection.Normalize();
        }
        else
        {
            bool updateIsFlipped = true;
            
            fireDirection = ControlsScript.InGameControls.StickWithName("Camera").Vector2;

            if (fireDirection == new Vector2())
            {
                if (PlayerScript.Instance.IsFlipped == false)
                {
                    fireDirection = Vector2.right;
                }
                else
                {
                    fireDirection = Vector2.left;
                }

                updateIsFlipped = false;
            }

            fireDirection.Normalize();

            // Setting humanoid's firePoint

            Vector2 localFirePoint = fireDirection;
            localFirePoint.Normalize();
            localFirePoint *= 0.3f;
            PlayerScript.Instance.FireOrThrowPoint.transform.position = playerPosition + localFirePoint;
            
            // Set isFlipped

            if (updateIsFlipped)
            {
                if (fireDirection.x > 0f)
                {
                    PlayerScript.Instance.SetIsFlipped(false);
                }
                else
                {
                    PlayerScript.Instance.SetIsFlipped(true);
                }
            }
        }

        return fireDirection;
    }

    private void UpdateCursorPosition(Vector2 fireDirection)
    {
        if (FiringCursorScript.Instance == null)
        {
            Debug.LogWarning("FiringCursorScript is not added to the scene!");
            return;
        }
        
        if (ControllerLayoutScript.ControllerLayout == ControllerLayout.KeyboardAndMouse)
        {
            Vector2 mousePosition = ControlsScript.MousePosition();
            FiringCursorScript.Instance.SetPosition(mousePosition);
            return;
        }
        
        Vector2 playerPosition = PlayerScript.Instance.Position();
        Vector2 localFirePoint = (Vector2)PlayerScript.Instance.FireOrThrowPoint.transform.position - playerPosition;
        
        int layerMask = 1 << 9;

        RaycastHit2D raycastHit = Physics2D.Raycast(PlayerScript.Instance.FireOrThrowPoint.transform.position, fireDirection, 3.8f, layerMask);

        if (raycastHit)
        {
            Vector2 resultPosition = raycastHit.point;

            if (resultPosition.y < playerPosition.y + localFirePoint.y - 2f)
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(new Vector2(resultPosition.x, playerPosition.y + localFirePoint.y - 2f)));
            }
            else
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(resultPosition));
            }
        }
        else
        {
            Vector2 resultPosition = (Vector2)PlayerScript.Instance.FireOrThrowPoint.transform.position + fireDirection * 3.8f;

            if (resultPosition.y < playerPosition.y + localFirePoint.y - 2f)
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(new Vector2(resultPosition.x, playerPosition.y + localFirePoint.y - 2f)));
            }
            else
            {
                FiringCursorScript.Instance.SetPosition(Camera.main.WorldToScreenPoint(resultPosition));
            }
        }
    }

    protected virtual void SpawnProjectile(Vector2 direction)
    {
        GameObject projectile = Instantiate(_projectilePrefab);
        
        projectile.transform.position = PlayerScript.Instance.FireOrThrowPoint.transform.position;

        projectile.GetComponent<Rigidbody2D>().velocity = direction * _projectileSpeed;
        projectile.GetComponent<Rigidbody2D>().AddTorque(_projectileTorque);

        IHavingAttacker havingAttacker = projectile.GetComponent<IHavingAttacker>();

        if (havingAttacker != null)
        {
            havingAttacker.SetAttackerScript(PlayerScript.Instance);
        }
    }

    protected virtual void UpdateFiringCursor()
    {
        if (_isCurrentWeapon == false || _showCursor == false)
        {
            FiringCursorScript.Instance.gameObject.SetActive(false);
            return;
        }

        if (PlayerScript.Instance.FrozenState == FrozenState.None)
        {
            FiringCursorScript.Instance.gameObject.SetActive(false);
        }
        
        // if (UIScript.Instance.CurrentUIModeScript == null && MainScript.Instance.FrozenState == FrozenState.None)
        // {
            FiringCursorScript.Instance.gameObject.SetActive(true);
        // }
        // else
        // {
        //     FiringCursorScript.Instance.gameObject.SetActive(false);
        // }
    }

    protected virtual void Attack(Vector2 fireDirection)
    {

    }

    protected virtual void UpdateParabola(Vector2 fireDirection)
    {
        if (_showParabola == false)
        {
            return;
        }

        ThrowDotsScript.Instance.SetParabola(PlayerScript.Instance.FireOrThrowPoint.transform.position, fireDirection, _projectileSpeed);
    }

    public override void CurrentWeaponUpdate()
    {
        base.CurrentWeaponUpdate();

        Vector2 fireDirection = GetFireDirection();

        UpdateCursorPosition(fireDirection);
        UpdateParabola(fireDirection);
        
        Attack(fireDirection);
    }
}
