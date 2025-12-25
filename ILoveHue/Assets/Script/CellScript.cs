using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CellScript : MonoBehaviour
{
    [SerializeField]
    GameObject EndCanvas;
    bool Finish;
    float Timer = 2.0f;
    public LevelScriptable levelData;
    class Cell
    {
        public int CellIndex;
        public Image image;
        public Rect CellRect;
        public bool CanDrag = true;
    }
    Canvas canvas;
    [SerializeField]
    GameObject ImageGO;
    List<Cell> cells;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LaunchCell()
    {
        cells = new List<Cell>();
        canvas = GetComponent<Canvas>();
        Vector2 ScreenSize = new Vector2(Screen.width, Screen.height);
        Vector2 ImageSize = new Vector2(ScreenSize.x / levelData.NbCell.x, ScreenSize.y / levelData.NbCell.y);
        Debug.Log(ScreenSize);
        Debug.Log(ImageSize);
        for (int i = 0; i < levelData.NbCell.x; i++)
        {
            for (int j = 0; j < levelData.NbCell.y; j++)
            {
                Color finalcolor = Color.white;

                Color leftColor = Color.Lerp(levelData.DLColor, levelData.ULColor, ((float)j / levelData.NbCell.y));
                Color rightColor = Color.Lerp(levelData.DRColor, levelData.URColor, ((float)j / levelData.NbCell.y));
                finalcolor = Color.Lerp(leftColor, rightColor, ((float)i / levelData.NbCell.x));

                Cell cell = new Cell();
                cell.CellIndex = (int)(j + i * levelData.NbCell.y);
                GameObject go = Instantiate(ImageGO);
                go.transform.parent = transform;
                cell.image = go.GetComponent<Image>();
                cell.image.transform.name = "image" + (j + i * levelData.NbCell.y).ToString();
                cell.image.GetComponent<DragAndDropScript>().MoveDelegate += ChangeCell;
                cell.image.GetComponent<DragAndDropScript>().finalPos = (int)(j + i * levelData.NbCell.y);
                cell.image.color = finalcolor;
                cell.image.rectTransform.sizeDelta = ImageSize;
                cell.image.rectTransform.position = new Vector3(ImageSize.x * i + ImageSize.x / 2f, ImageSize.y * j + ImageSize.y / 2f, 0);
                Vector2 BeginRect = new Vector2(ImageSize.x * i, ImageSize.y * j);
                cell.CellRect = new Rect(BeginRect, cell.image.rectTransform.sizeDelta);
                switch (levelData.typeLock)
                {
                    case LevelScriptable.LockType.BORDER:
                        if (i == 0 || j == 0 || i == levelData.NbCell.x - 1 || j == levelData.NbCell.y - 1)
                        {
                            Debug.Log(i + " " + j);
                            cell.image.GetComponent<DragAndDropScript>().canDrag = false;
                            cell.CanDrag = false;
                        }
                        break;
                    case LevelScriptable.LockType.LINE:

                        if (j % 2 == 0)
                        {
                            cell.image.GetComponent<DragAndDropScript>().canDrag = false;
                            cell.CanDrag = false;
                        }
                        break;
                    case LevelScriptable.LockType.ROW:

                        if (i % 2 == 0)
                        {
                            cell.image.GetComponent<DragAndDropScript>().canDrag = false;
                            cell.CanDrag = false;
                        }

                        break;
                    default:
                        break;
                }
                cells.Add(cell);
            }
        }
        Randomize();
    }

    void Randomize()
    {
        List<Cell> DraggableCells = new List<Cell>();
        foreach (Cell cell in cells)
        {
            if (cell.CanDrag)
            {
                DraggableCells.Add(cell);
            }
        }
        for (int i = 0; i < DraggableCells.Count; i++)
        {
            int randomWith = Random.Range(0, DraggableCells.Count);

            int oldCell = DraggableCells[i].CellIndex;
            int newCell = DraggableCells[randomWith].CellIndex;
            Image tempImage = cells[oldCell].image;

            cells[oldCell].image = cells[newCell].image;
            cells[oldCell].image.rectTransform.position = new Vector3(cells[oldCell].CellRect.x + cells[oldCell].CellRect.width / 2f, cells[oldCell].CellRect.y + cells[oldCell].CellRect.height / 2f, 0);

            cells[newCell].image = tempImage;
            cells[newCell].image.rectTransform.position = new Vector3(cells[newCell].CellRect.x + cells[newCell].CellRect.width / 2f, cells[newCell].CellRect.y + cells[newCell].CellRect.height / 2f, 0);

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Finish)
        {
            Timer -= Time.deltaTime;
            if (Timer < 0)
            {
                SceneManager.LoadScene("Menu");
            }
        }
    }

    void ChangeCell(Vector2 _oldPos, Vector2 _newPos)
    {
        int oldCell = FindCell(_oldPos).CellIndex;
        int newCell = FindCell(_newPos).CellIndex;
        if (cells[newCell].CanDrag)
        {
            Image tempImage = cells[oldCell].image;
            Debug.Log(_oldPos + " echange avec " + _newPos);
            Debug.Log(cells[oldCell].CellRect + " echange avec " + cells[newCell].CellRect);
            Debug.Log(cells[oldCell].image.transform.name + " echange avec " + cells[newCell].image.transform.name);

            cells[oldCell].image = cells[newCell].image;
            cells[oldCell].image.rectTransform.position = new Vector3(cells[oldCell].CellRect.x + cells[oldCell].CellRect.width / 2f, cells[oldCell].CellRect.y + cells[oldCell].CellRect.height / 2f, 0);

            cells[newCell].image = tempImage;
            cells[newCell].image.rectTransform.position = new Vector3(cells[newCell].CellRect.x + cells[newCell].CellRect.width / 2f, cells[newCell].CellRect.y + cells[newCell].CellRect.height / 2f, 0);
            if (CheckVictory())
            {
                EndCanvas.SetActive(true);
                Finish = true;
            }
        }
        else
        {
            cells[oldCell].image.rectTransform.position = new Vector3(cells[oldCell].CellRect.x + cells[oldCell].CellRect.width / 2f, cells[oldCell].CellRect.y + cells[oldCell].CellRect.height / 2f, 0);
        }
    }

    Cell FindCell(Vector2 _pos)
    {
        foreach (var cell in cells)
        {
            if (PosInImage(_pos, cell.CellRect))
            {
                return cell;
            }
        }
        return new Cell();
    }

    bool PosInImage(Vector2 _pos, Rect _rect)
    {

        return (_pos.x > _rect.x &&
            _pos.y > _rect.y &&
            _pos.x < _rect.x + _rect.width &&
            _pos.y < _rect.y + _rect.height);
    }
    bool CheckVictory()
    {
        foreach (var cell in cells)
        {
            if (cell.CellIndex != cell.image.GetComponent<DragAndDropScript>().finalPos)
            {
                return false;
            }
        }
        return true;
    }
}
