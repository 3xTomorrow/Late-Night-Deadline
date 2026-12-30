using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class PlayerVisualChanger : MonoBehaviour
{
    private enum Direction
    {
        North,
        South,
        East,
        West
    }
    
    [SerializeField] private Transform playerT;
    
    [Header("Player Visuals")]
    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;
    
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private Direction _currentDirection;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        _spriteRenderer.sprite = downSprite;
    }

    private void Update()
    {
        transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        
        //bug here fix: isMoving state in animator turns on somehow and
        //then doesn't come back. Sloppy writing bc tired bc I took antihistamine,
        //sorry future me.
        if (InputManager.IsMoving)
        {
            _animator.SetBool("isMoving", true);
        }
        else
        {
            _animator.SetBool("isMoving", false);
        }
        
        float currPlayerRotation = playerT.rotation.eulerAngles.z;
        switch (_currentDirection)
        {
            case Direction.North:
                // print("facing north | rotation: " + currPlayerRotation);
                if (currPlayerRotation is (> 50 and <= 0) or (<= 360 and > 310))
                {
                    _spriteRenderer.sprite = upSprite;
                }
                else 
                    CheckDirection(currPlayerRotation);
                break;
            case Direction.South:
                // print("facing south | rotation: " + currPlayerRotation);
                if(currPlayerRotation is > 130 and < 230)
                    _spriteRenderer.sprite = downSprite;
                else
                    CheckDirection(currPlayerRotation);
                break;
            case Direction.East:
                // print("facing east |  rotation: " + currPlayerRotation);
                if(currPlayerRotation is > 220 and < 320)
                    _spriteRenderer.sprite = rightSprite;
                else
                    CheckDirection(currPlayerRotation);
                break;
            case Direction.West:
                // print("facing west | rotation: " + currPlayerRotation);
                if (currPlayerRotation is > 40 and <140)
                    _spriteRenderer.sprite = leftSprite;
                else
                    CheckDirection(currPlayerRotation);
                break;
        }
    }

    private void CheckDirection(float rotation)
    {
        if (rotation is (< 40 and >=0) or (<= 360 and > 340))
        {
            _currentDirection = Direction.North;
        }

        if (rotation is > 50 and < 130)
        {
            _currentDirection = Direction.West;
        }

        if (rotation is > 140 and < 220)
        {
            _currentDirection = Direction.South;
        }

        if (rotation is > 230 and < 310)
        {
            _currentDirection = Direction.East;
        }
    }
}
