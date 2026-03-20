namespace cw3;

public interface Borrowed
{
    string name { get; set; }
    bool isBorrowed { get; set; }
    DateTime dataOd { get; set; }
    DateTime dataDo { get; set; }

    void showInfo();
}