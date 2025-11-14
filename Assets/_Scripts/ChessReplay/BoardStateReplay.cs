using System.Collections.Generic;
using System.Linq;
using ChessMainLoop;
using UnityEngine;

namespace ChessReplay
{
    public class BoardStateReplay : Singleton<BoardStateReplay>
    {
        [SerializeField] private int _boardSize;
        [SerializeField] private List<ReplayPiece> _blackPieces;
        [SerializeField] private List<ReplayPiece> _whitePieces;
        [Header("ReplayPiece prefabs")]
        [SerializeField] private ReplayPiece _whiteQueen;
        [SerializeField] private ReplayPiece _blackQueen;
        [SerializeField] private ReplayPiece _whiteBishop;
        [SerializeField] private ReplayPiece _blackBishop;
        [SerializeField] private ReplayPiece _whiteRook;
        [SerializeField] private ReplayPiece _blackRook;
        [SerializeField] private ReplayPiece _whiteKnight;
        [SerializeField] private ReplayPiece _blackKnight;
        private ReplayPiece[,] _gridState;
        private Dictionary<int, ReplayPiece> _killedDict;
        private Dictionary<int, ReplayPiece[]> _promotedOnesDict;

        public static float Offset = 1.5f;
        public int BoardSize { get => _boardSize; }
        

        /// <summary>
        /// Resets grid state and positions of all pieces.
        /// </summary>
        public void InitializeGrid()
        {
            _promotedOnesDict = new Dictionary<int, ReplayPiece[]>();
            _gridState = new ReplayPiece[_boardSize, _boardSize];
            _killedDict = new Dictionary<int, ReplayPiece>();

            for (int i = 0; i < _gridState.GetLength(0); i++)
            {
                for (int j = 0; j < _gridState.GetLength(1); j++)
                {
                    _gridState[i, j] = null;
                }
            }

            Vector3 position = new Vector3();

            for (int i = 0; i < _blackPieces.Count; i++)
            {
                ReplayPiece piece = _blackPieces[i];
                var location = piece.Location;
                _gridState[location.Row, location.Column] = piece;
                position.x = piece.Location.Row;
                position.z = piece.Location.Column;
                position *= Offset;
                position.y = piece.transform.localPosition.y;
                piece.transform.localPosition = position;
            }

            for (int i = 0; i < _whitePieces.Count; i++)
            {
                ReplayPiece piece = _whitePieces[i];
                var location = piece.Location;
                _gridState[location.Row, location.Column] = piece;
                position.x = piece.Location.Row;
                position.z = piece.Location.Column;
                position *= Offset;
                position.y = piece.transform.localPosition.y;
                piece.transform.localPosition = position;
            }
        }

        /// <summary>
        /// Moves piece located on first paramter to location of second parameter. Stores pieces killed or promoted by turn counter parameter.
        /// </summary>
        /// If end position vector is negative, based on the value chooses a piece to replace pawn with for promotion or kills en passanted piece
        public void MovePiece(Vector2 startPosition, Vector2 endPosition, int turnCount)
        {
            if (_gridState == null)
            {
                InitializeGrid();
            }

            int startX = (int)startPosition.x;
            int startY = (int)startPosition.y;
            int endX = (int)endPosition.x;
            int endY = (int)endPosition.y;

            //Parameter -1 signifies piece got passanted, and from -2 to -9 resembles index
            //of piece mesh to replace pawn with
            if (endPosition.x == -1)
            {

                _killedDict.Add(turnCount, _gridState[startX, startY]);
                _gridState[startX, startY].gameObject.SetActive(false);
                _gridState[startX, startY] = null;
                return;
            }
            if(startPosition.x == -1)
            {
                return;
            }
            else if (endPosition.x < -1 || startPosition.x < -1)
            {
                PromotePawn(startPosition, _gridState[startX, startY],
                    (ChessPieceType)endPosition.x, turnCount);
                return;
            }
            else
            {
                if (_gridState[endX, endY] != null)
                {
                    _killedDict.Add(turnCount, _gridState[endX, endY]);
                    _gridState[endX, endY].gameObject.SetActive(false);
                }

                _gridState[endX, endY] = _gridState[startX, startY];
                _gridState[startX, startY] = null;
                _gridState[endX, endY].transform.localPosition = new Vector3(endPosition.x * Offset,
                    _gridState[endX, endY].transform.localPosition.y, endPosition.y * Offset);
            }
        }

        public void PromotePawn(Vector3 endPosition, ReplayPiece pawn, ChessPieceType pieceType, int turnCount)
        {
            /*
             * Nadopuniti metodu logikom koja izvodi akciju promocije pijuna u odabranu figuru definiranu parametrom pieceType.
             */
            
            ReplayPiece new_piece = null;

            switch (pieceType)
            {
                case ChessPieceType.BlackBishop:
                    new_piece = _blackBishop;
                    break;
                case ChessPieceType.BlackKnight:
                    new_piece = _blackKnight;
                    break;
                case ChessPieceType.BlackQueen:
                    new_piece = _blackQueen;
                    break;
                case ChessPieceType.BlackRook:
                    new_piece = _blackRook;
                    break;

                case ChessPieceType.WhiteBishop:
                    new_piece = _whiteBishop;
                    break;
                case ChessPieceType.WhiteKnight:
                    new_piece = _whiteKnight;
                    break;
                case ChessPieceType.WhiteQueen:
                    new_piece = _whiteQueen;
                    break;
                case ChessPieceType.WhiteRook:
                    new_piece = _whiteRook;
                    break;
            }

            ReplayPiece replayPiece = Instantiate(new_piece, PieceController.Instance.transform);
            pawn.gameObject.SetActive(false);
            replayPiece.transform.localPosition = new Vector3(
                endPosition.x * Offset,
                0.0f,
                endPosition.y * Offset
            );
            _gridState[(int)endPosition.x, (int)endPosition.y] = replayPiece;
            _promotedOnesDict[turnCount] = new ReplayPiece[]{pawn, replayPiece};
        }

        /// <summary>
        /// Replays last move by playing it backwards.
        /// </summary>
        public void UndoMove(Vector2 startPosition, Vector2 endPosition, int turnCount)
        {
            /*
             * Nadopuniti metodu logikom za vraćanje poteza unazad. Također je potrebno vratiti figure koje su potencijalno bile
             * pojedene taj potez ili pijuna koji se promovirao u novu figuru.
             */

            if (_gridState == null)
                InitializeGrid();

            int i1 = (int)startPosition.x;
            int i2 = (int)startPosition.y;
            int i3 = (int)endPosition.x;
            int i4 = (int)endPosition.y;

            if (i3 == i4 && i3 < 0)
            {
                // SPECIAL CASES
                switch (i3)
                {
                    case -1: // passantable
                        if (_killedDict.ContainsKey(turnCount))
                        {
                            ReplayPiece replayPiece = _killedDict[turnCount];
                            
                            _killedDict.Remove(turnCount);
                            replayPiece.gameObject.SetActive(true);

                            _gridState[i1, i2] = replayPiece;
                            
                            replayPiece.gameObject.transform.localPosition = new Vector3(
                                i1 * Offset,
                                0.0f,
                                i2 * Offset
                            );
                        }
                        break;

                    default: // pawn promotion
                        if (_promotedOnesDict.ContainsKey(turnCount))
                        {
                            ReplayPiece replayPiece_pawn = _promotedOnesDict[turnCount][0];
                            ReplayPiece replayPiece_promoted = _promotedOnesDict[turnCount][1];
                            _promotedOnesDict.Remove(turnCount);

                            replayPiece_promoted.gameObject.SetActive(false);
                            Destroy(replayPiece_promoted.gameObject);
                            replayPiece_pawn.gameObject.SetActive(true);

                            _gridState[i1, i2] = replayPiece_pawn;

                            replayPiece_pawn.gameObject.transform.localPosition = new Vector3(
                                i1 * Offset,
                                0.0f,
                                i2 * Offset
                            );
                        }
                        break;
                }
            }
            else
            {
                // NORMAL UNDO
                if (_gridState[i3, i4] != null)
                {
                    _gridState[i1, i2] = _gridState[i3, i4];

                    _gridState[i1, i2].gameObject.transform.localPosition = new Vector3(
                        i1 * Offset,
                        0.0f,
                        i2 * Offset  
                    );

                    if (_killedDict.ContainsKey(turnCount))
                    {
                        //Debug.Log(_killedDict[turnCount]);
                        ReplayPiece replayPiece = _killedDict[turnCount];
                        _killedDict.Remove(turnCount);

                        _gridState[i3, i4] = replayPiece;
                        
                        replayPiece.gameObject.SetActive(true);
                        replayPiece.gameObject.transform.localPosition = new Vector3(
                                i3 * Offset,
                                0.0f,
                                i4 * Offset
                        );
                    }
                    else 
                        _gridState[i3, i4] = null;
                }
            }
        }
    }
}