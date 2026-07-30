using UnityEngine;

public interface IDropable
{
    public void dropItem();
    public void showDropText();
    public void hideDropText();

    GameObject dropText { get; set; }
}
