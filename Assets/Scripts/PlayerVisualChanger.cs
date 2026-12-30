using System.Collections;
using System.Diagnostics;
using Unity.VisualScripting;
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
    
    [Header("Player Visual GameObjects")]
    [SerializeField] private SpriteRenderer downSprite;
    [SerializeField] private SpriteRenderer upSprite;
    [SerializeField] private SpriteRenderer leftSprite;
    [SerializeField] private SpriteRenderer rightSprite;

    private Animator _downAnimator;
    private Animator _upAnimator;
    private Animator _leftAnimator;
    private Animator _rightAnimator;
        
    private Direction _currentDirection;

    private bool changedDirection = false;

    private void Start()
    {
        _downAnimator = downSprite.GameObject().GetComponent<Animator>();
        _upAnimator = upSprite.GameObject().GetComponent<Animator>();
        _leftAnimator = leftSprite.GameObject().GetComponent<Animator>();
        _rightAnimator = rightSprite.GameObject().GetComponent<Animator>();
    }
    
    private void Update()
    {

        if (InputManager.IsMovingBackward || InputManager.IsMoving)
        {
            _downAnimator.SetBool("isMoving", true);
            _upAnimator.SetBool("isMoving", true);
            _leftAnimator.SetBool("isMoving", true);
            _rightAnimator.SetBool("isMoving", true);
        }
        else
        {
            _downAnimator.SetBool("isMoving", false);
            _upAnimator.SetBool("isMoving", false);
            _leftAnimator.SetBool("isMoving", false);
            _rightAnimator.SetBool("isMoving", false);
        }
        
        float currPlayerRotation = playerT.rotation.eulerAngles.z;
        switch (_currentDirection)
        {
            case Direction.North:
                // print("facing north | rotation: " + currPlayerRotation);
                if (currPlayerRotation is (> 50 and <= 0) or (<= 360 and > 310))
                    ChangeVisual(_currentDirection);
                else 
                    CheckDirection(currPlayerRotation);
                break;
            case Direction.South:
                // print("facing south | rotation: " + currPlayerRotation);
                if(currPlayerRotation is > 130 and < 230)
                    ChangeVisual(_currentDirection);
                else
                    CheckDirection(currPlayerRotation);
                break;
            case Direction.East:
                // print("facing east |  rotation: " + currPlayerRotation);
                if(currPlayerRotation is > 220 and < 320)
                    ChangeVisual(_currentDirection);
                else
                    CheckDirection(currPlayerRotation);
                break;
            case Direction.West:
                // print("facing west | rotation: " + currPlayerRotation);
                if (currPlayerRotation is > 40 and <140)
                    ChangeVisual(_currentDirection);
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

    private void ChangeVisual(Direction direction)
    {
        downSprite.enabled = false;
        upSprite.enabled = false;
        leftSprite.enabled = false;
        rightSprite.enabled = false;

        switch (direction)
        {
            case Direction.North:
                upSprite.enabled = true;
                break;
            case Direction.South:
                downSprite.enabled = true;
                break;
            case Direction.East:
                rightSprite.enabled = true;
                break;
            case Direction.West:
                leftSprite.enabled = true;
                break;
        }
    }
}
