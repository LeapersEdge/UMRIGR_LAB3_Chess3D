using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ChessReplay
{ 
    public class ReplayController : MonoBehaviour
    {
        [SerializeField] private AudioSource _moveSound;
        [SerializeField] private float _turnSpeed = 1f;
        private List<List<Vector2>> _moveList;
        private int _turnCount;
        private IEnumerator _automaticTurns;
        private float _timeSinceLeft;
        private float _timeSinceRight;
        private IEnumerator _automaticTurnsCoroutine;

        public float TurnSpeed { get => _turnSpeed; set => _turnSpeed = value; }

        /// <summary>
        /// Loads moveset data from file selected by index parameter and starts autoplay.
        /// </summary>
        public void Initialize(int fileIndex)
        {
            _moveList = DataLoader.LoadData(fileIndex);
            _automaticTurns = AutomaticTurns();
            _turnCount = 0;
            StartAutoPlay();
        }

        private void Update()
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                {
                    LastTurn();
                    _timeSinceLeft = Time.time;
                }
                else if (Time.time - _timeSinceLeft > _turnSpeed)
                {
                    LastTurn();
                    _timeSinceLeft = Time.time;
                }
            }

            if (Input.GetKey(KeyCode.RightArrow))
            {
                if (Input.GetKeyDown(KeyCode.RightArrow))
                {
                    NextTurn();
                    _timeSinceRight = Time.time;
                }
                else if (Time.time - _timeSinceRight > _turnSpeed)
                {
                    NextTurn();
                    _timeSinceRight = Time.time;
                }
            }
        }

        public void StartAutoPlay()
        {
            if (_automaticTurnsCoroutine == null)
            {
                _automaticTurnsCoroutine = _automaticTurns;
                StartCoroutine(_automaticTurnsCoroutine);
            }
        }

        /// <summary>
        /// Stops autoplay of turns and plays past turn if it exists.
        /// </summary>
        public void LastTurn()
        {
            if (_turnCount > 0)
            {
                /*
                 * Nadopuniti metodu logikom koja vraća unazad i izvodi prošli izvedeni potez.
                 */

                StopAutoplay();

                --_turnCount;
                
                //Debug.Log("");
                for (int i = _moveList[_turnCount].Count - 1; i >= 0; i-=2)
                {
                    Vector2 old_pose = _moveList[_turnCount][i - 1];
                    Vector2 new_pose = _moveList[_turnCount][i - 0];

                    //Debug.Log((int)old_pose.x + " " + (int)old_pose.y + " " + (int)new_pose.x + " " + (int)new_pose.y);
                    BoardStateReplay.Instance.UndoMove(old_pose, new_pose, _turnCount);    
                }

                if (_moveSound != null)
                    _moveSound.Play();
            }
        }

        /// <summary>
        /// Stops autoplay of turns and plays folowing turn if it exists.
        /// </summary>
        public void NextTurn()
        {
            if (_turnCount < _moveList.Count)
            {
                /*
                 * Nadopuniti metodu logikom koja izvodi slijedeći spremljeni potez.
                 */
                StopAutoplay();

                //Debug.Log("");
                for (int i = 0; i < _moveList[_turnCount].Count; i+=2)
                {
                    Vector2 old_pose = _moveList[_turnCount][0 + i];
                    Vector2 new_pose = _moveList[_turnCount][1 + i];

                    //Debug.Log((int)old_pose.x + " " + (int)old_pose.y + " " + (int)new_pose.x + " " + (int)new_pose.y);
                    BoardStateReplay.Instance.MovePiece(old_pose, new_pose, _turnCount);    
                }

                ++_turnCount;

                if (_moveSound != null)
                    _moveSound.Play();
            }
        }

        private IEnumerator AutomaticTurns()
        {
            while (_turnCount < _moveList.Count)
            {
                NextTurn();

                yield return new WaitForSeconds(_turnSpeed);
            }
        }

        public void StopAutoplay()
        {
            if (_automaticTurnsCoroutine != null)
            {
                StopCoroutine(_automaticTurnsCoroutine);
                _automaticTurnsCoroutine = null;
            }
        }
    }
}