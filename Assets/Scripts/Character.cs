using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class Character : MonoBehaviour
{
    public event EventHandler<OnCharacterDragEventArgs> OnCharacterDrag;
    public class OnCharacterDragEventArgs: EventArgs
    {
        public Character character;
        public float scale;
    }
    public event EventHandler<OnCharacterPutEventArgs> OnCharacterPut;
    public class OnCharacterPutEventArgs : EventArgs
    {
        public Character character;
    }

    [SerializeField] private BaseLocation currentCharacterLocation;
    [SerializeField] private ObserveCloudUI observeCloudUI;

    private Collider2D col;
    private Vector3 startPosition;

    private void Awake()
    {

        col = GetComponent<Collider2D>();
    }

    private void OnMouseDown()
    {
        startPosition = transform.position;
        transform.position = MouseToWorld();
        OnCharacterDrag?.Invoke(this, new OnCharacterDragEventArgs
        {
            character = this,
            scale = 1.3f,
        });
        observeCloudUI.HideCloud();
    }

    private void OnMouseDrag()
    {
        transform.position = MouseToWorld();
    }

    private void OnMouseUp()
    {
        col.enabled = false;
        Collider2D hitCollider = Physics2D.OverlapPoint(transform.position);
        col.enabled = true;
        OnCharacterDrag?.Invoke(this, new OnCharacterDragEventArgs
        {
            character = this,
            scale = 1f,
        });
        if (hitCollider != null && hitCollider.TryGetComponent(out BaseLocation baseLocation))
        {
            baseLocation.CharacterSpawned(this);
            currentCharacterLocation = baseLocation;
            Cinemachine.Instance.FocusCameraOnLocation(baseLocation);
            
            OnCharacterPut?.Invoke(this, new OnCharacterPutEventArgs
            {
                character = this,
            });
        }
        else
        {
            transform.position = startPosition;
        }
        
    }

    private Vector3 MouseToWorld()
    {
        Vector3 mousePosition = (Vector3)Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousePosition.z = -2f;
        return mousePosition;
    }

    public BaseLocation GetCurrentLocation()
    {
        return currentCharacterLocation;
    }

    public void SelfDestroy(Character character)
    {
        Destroy(gameObject);
    }

    public void ChangeObserveCloud(bool isSafe)
    {
        if (isSafe)
        {
            observeCloudUI.SafeCloud();
        }
        else
        {
            observeCloudUI.DeadCloud();
        }
    }
}
