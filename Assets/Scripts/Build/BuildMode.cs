using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Market, yerleştirme ve düzenleme modu. Satın alınan ya da düzenlemede tıklanan eşya imleçle gezer, sol tıkla bırakılır.
/// Sahneye elle eklemek gerekmez, PointerInput olan her sahnede kendini kurar.
/// Yerleştirirken karakter yürümez, sürükleyerek kamera döndürme çalışmaya devam eder.
/// </summary>
public class BuildMode : MonoBehaviour
{
    static readonly Color GridColor = new Color(1f, 1f, 1f, 0.45f);
    const float SeatSnap = 0.5f;                // sandalye, masanın oturma yerine bu kadar yaklaşınca oraya oturur
    static readonly string[] StarterSet = { "Ahşap Masa", "Plastik Sandalye", "Eski Bilgisayar" };

    Camera worldCamera;
    StartGate.LayoutSpawner office;
    PointerInput pointer;
    BuildUI ui;
    GameObject grid;
    NavMeshAgent[] agents;
    ClickToMove[] movers;

    Furniture held;             // imleçteki eşya
    Furniture replaced;         // bırakılınca yerine geçilecek eski eşya
    bool buying;                // eldeki yeni alındı, vazgeçilirse para geri gelir
    bool editing;
    int turns;                  // çeyrek dönüş sayısı
    bool canPlace;
    Pose oldPose;               // düzenlemede vazgeçilirse geri dönülecek yer
    Furniture oldTable;

    // Oyunun tek parası GameState'te. GameManager olmayan sahnede (Office) market kendi parasıyla denenir.
    static StartGate.GameState State => StartGate.GameManager.Instance != null ? StartGate.GameManager.Instance.State : null;
    int ownMoney = FurnitureCatalog.StartingMoney;
    int shownMoney;
    StartGate.GameState shownState;

    public int Money => State != null ? Mathf.FloorToInt(State.Money) : ownMoney;
    public event Action<int> MoneyChanged;
    public bool IsBuilding => held != null || editing;

    /// <summary>Eşya yerleştiriliyor ya da düzenleniyor: zaman durur, ekranlar gizlenir ki ofis görünsün ve tıklama arayüze takılmasın.</summary>
    public static bool Placing { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= Install;
        SceneManager.sceneLoaded += Install;
    }

    static void Install(Scene scene, LoadSceneMode mode)
    {
        if (FindAnyObjectByType<PointerInput>() == null || FindAnyObjectByType<BuildMode>() != null) return;
        new GameObject("BuildMode").AddComponent<BuildMode>();
    }

    void Awake()
    {
        worldCamera = Camera.main;
        office = FindAnyObjectByType<StartGate.LayoutSpawner>();
        OfficeGrid.CellsX = office != null ? 16 : 20;                              // StartGate ofisi 8 x 8, eski oda 10 x 7 m
        OfficeGrid.CellsZ = office != null ? 16 : 14;
        pointer = FindAnyObjectByType<PointerInput>();

        grid = new GameObject("Grid");
        grid.transform.SetParent(transform, false);
        grid.AddComponent<MeshFilter>().mesh = OfficeGrid.CreateLineMesh();
        var gridRenderer = grid.AddComponent<MeshRenderer>();
        gridRenderer.material = Resources.Load<Material>("Build/Overlay");
        gridRenderer.material.color = GridColor;
        grid.SetActive(false);

        ui = gameObject.AddComponent<BuildUI>();
        ui.Create();
        ui.BuyRequested += Buy;
        ui.EditRequested += Edit;
        ui.CancelRequested += Back;
        ui.SetMoney(Money);

        StartGate.Workplaces.SetActive(office != null);
        if (office == null) return;
        office.HandOverDesks();
        CreateStarterSet();
    }

    void OnDestroy()
    {
        Placing = false;
        StartGate.Workplaces.SetActive(false);
    }

    void Update()
    {
        ui.SetVisible(StartGate.GameManager.Instance == null || !StartGate.GameManager.Instance.Arriving);
        ui.SetAvailable(State == null || State.Phase == StartGate.Phase.ProjeSec || State.Phase == StartGate.Phase.Uretim);

        if (State != shownState)
        {
            if (shownState != null) Clear();
            shownState = State;
        }

        if (Money != shownMoney)       // oyun gelir getirdikçe kartlar açılır
        {
            shownMoney = Money;
            ShowMoney();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (IsBuilding) Back();
                else ui.CloseMarket();
            }
            if (keyboard.rKey.wasPressedThisFrame) turns++;
        }

        Mouse mouse = Mouse.current;
        if (held == null || mouse == null) return;
        if (mouse.rightButton.wasPressedThisFrame) turns++;
        MoveHeld(mouse.position.ReadValue());
    }

    void Buy(FurnitureItem item)
    {
        if (IsBuilding || Money < item.Price) return;
        ChangeMoney(-item.Price);
        buying = true;
        turns = 0;
        held = Furniture.Create(item, transform);
        held.SetSolid(false);
        Enter();
        MoveHeld(new Vector2(Screen.width, Screen.height) * 0.5f);
    }

    void Edit()
    {
        if (IsBuilding) return;
        editing = true;
        Enter();
    }

    void Enter()
    {
        Placing = true;
        agents = FindObjectsByType<NavMeshAgent>();
        movers = FindObjectsByType<ClickToMove>();
        foreach (ClickToMove mover in movers) mover.enabled = false;
        pointer.Clicked += Click;

        // Kamera sokakta ya da amfideyse ızgara görünmez, ofise dön
        if (StartGate.GameManager.Instance != null && StartGate.GameManager.Instance.View != null) StartGate.GameManager.Instance.View.ShowOffice();
        grid.SetActive(true);
        ShowHelp();
    }

    void Exit()
    {
        held = replaced = null;
        editing = buying = Placing = false;
        pointer.Clicked -= Click;
        foreach (ClickToMove mover in movers)
        {
            if (mover != null) mover.enabled = true;
        }
        grid.SetActive(false);
        ui.ShowNormalMode();
    }

    void ShowHelp()
    {
        if (held != null) ui.ShowBuildMode($"{held.Item.Name}:  Sol tık bırak   |   R / sağ tık döndür   |   Esc vazgeç", "Vazgeç");
        else ui.ShowBuildMode("Düzenleme:  Taşımak ya da döndürmek istediğin eşyaya tıkla", "Bitir");
    }

    /// <summary>Esc ve çubuktaki tuş: eldekinden vazgeçer, el boşsa düzenlemeyi bitirir.</summary>
    void Back()
    {
        if (held == null)
        {
            if (editing) Exit();
            return;
        }

        if (buying)
        {
            ChangeMoney(held.Item.Price);
            held.Remove();
            Exit();
            return;
        }

        held.Table = oldTable;
        held.transform.SetPositionAndRotation(oldPose.position, oldPose.rotation);
        held.BringParts();
        Drop();
    }

    /// <summary>Yeni oyun: alınmış eşyalar kalkar, başlangıç takımı gelir.</summary>
    void Clear()
    {
        if (IsBuilding) Exit();
        for (int i = Furniture.All.Count - 1; i >= 0; i--) Furniture.All[i].Remove();
        if (office != null) CreateStarterSet();
    }

    /// <summary>Kurucunun masası, sandalyesi ve bilgisayarı. Bunlar da düzenlemede taşınır.</summary>
    void CreateStarterSet()
    {
        Furniture desk = null;
        foreach (string itemName in StarterSet)
        {
            Furniture furniture = Furniture.Create(Array.Find(FurnitureCatalog.Items, item => item.Name == itemName), transform);
            if (desk == null)
            {
                desk = furniture;
                Pose seat = StartGate.OfficeSpots.Desks[0];
                desk.transform.SetPositionAndRotation(seat.position + (desk.transform.position - desk.Seat.position), seat.rotation);
            }
            else furniture.Table = desk;
        }
        desk.BringParts();
        Physics.SyncTransforms();
    }

    void Click(Vector2 screenPosition)
    {
        if (held == null) PickUp(screenPosition);
        else Place(screenPosition);
    }

    void PickUp(Vector2 screenPosition)
    {
        held = Under(worldCamera.ScreenPointToRay(screenPosition));
        if (held == null) return;
        oldPose = new Pose(held.transform.position, held.transform.rotation);
        oldTable = held.Table;
        turns = Mathf.RoundToInt(held.transform.eulerAngles.y / 90f);
        held.SetSolid(false);
        ShowHelp();
    }

    void Place(Vector2 screenPosition)
    {
        MoveHeld(screenPosition);
        if (!canPlace) return;

        if (replaced != null)
        {
            // Yeni masa, eskisinin sandalyesini ve bilgisayarını devralır
            foreach (Furniture part in Furniture.All)
                if (part.Table == replaced) part.Table = held;
            replaced.Remove();
            held.BringParts();
        }
        if (buying && !held.Item.IsUpgrade) State?.AddDecor(held.Item.Name);
        Drop();
    }

    void Drop()
    {
        held.SetBlocked(false);
        held.SetSolid(true);
        held = replaced = null;
        AdoptChairs();
        Physics.SyncTransforms();
        if (editing) ShowHelp();
        else Exit();
    }

    /// <summary>Önce sandalye, sonra önüne masa konduysa sandalye o masanın olur.</summary>
    static void AdoptChairs()
    {
        foreach (Furniture chair in Furniture.All)
        {
            if (chair.Group != Furniture.ChairGroup || chair.Table != null) continue;
            Furniture desk = DeskBySeat(chair.transform.position);
            if (desk == null || desk.Part(Furniture.ChairGroup) != null) continue;
            chair.Table = desk;
            chair.FollowTable();
        }
    }

    /// <summary>Kasaya ekler, eksi değer düşer. GameManager yokken maaş ödemesi kasayı sıfırın altına indirebilir.</summary>
    public void ChangeMoney(int amount)
    {
        if (State == null) ownMoney += amount;
        else if (amount < 0) State.TrySpend(-amount);
        else State.Refund(amount);
        ShowMoney();
    }

    void ShowMoney()
    {
        ui.SetMoney(Money);
        MoneyChanged?.Invoke(Money);
    }

    void MoveHeld(Vector2 screenPosition)
    {
        Ray ray = worldCamera.ScreenPointToRay(screenPosition);
        canPlace = false;
        if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance))
        {
            Vector3 point = ray.GetPoint(distance);
            replaced = null;
            held.Table = null;
            if (!Snap(point, Under(ray)))
            {
                Vector2Int cells = held.Item.Cells;
                if (turns % 2 != 0) cells = new Vector2Int(cells.y, cells.x);
                held.transform.SetPositionAndRotation(OfficeGrid.Snap(point, cells), Quaternion.Euler(0f, turns * 90f, 0f));
            }
            held.BringParts();
            canPlace = IsFree(held);
            foreach (Furniture part in Furniture.All)
                if (part.Table == held && !IsFree(part)) canPlace = false;
        }
        held.SetBlocked(!canPlace);
    }

    /// <summary>Bilgisayar masanın üstüne, sandalye masanın önüne oturur. Yeni alınan daha iyi eşya eskisinin yerine geçer.</summary>
    bool Snap(Vector3 point, Furniture under)
    {
        Furniture desk = under == null || under.Group == Furniture.DeskGroup ? under : under.Table;

        if (held.Group == Furniture.DeskGroup)
        {
            if (desk == null || !Beats(desk)) return false;
            replaced = desk;
            held.transform.SetPositionAndRotation(desk.transform.position, desk.transform.rotation);
            return true;
        }

        if (held.Group == Furniture.ChairGroup && (under == null || under.Group != Furniture.ChairGroup)) desk = DeskBySeat(point);
        else if (held.Group != Furniture.ChairGroup && held.Group != Furniture.PcGroup) return false;
        if (desk == null) return false;

        Furniture old = desk.Part(held.Group);
        if (old != null && !Beats(old)) return false;
        replaced = old;
        held.Table = desk;
        held.FollowTable();
        return true;
    }

    bool Beats(Furniture old) => buying && held.Level > old.Level;

    static Furniture DeskBySeat(Vector3 point)
    {
        foreach (Furniture desk in Furniture.All)
        {
            if (desk.Group != Furniture.DeskGroup) continue;
            Vector3 away = desk.Seat.position - point;
            away.y = 0f;
            if (away.magnitude < SeatSnap) return desk;
        }
        return null;
    }

    /// <summary>İmlecin altındaki eşya. Eldeki eşyanın collider'ı kapalıdır, o sayılmaz.</summary>
    static Furniture Under(Ray ray) =>
        Physics.Raycast(ray, out RaycastHit hit, 200f, Physics.AllLayers, QueryTriggerInteraction.Ignore) ? hit.collider.GetComponent<Furniture>() : null;

    bool IsFree(Furniture furniture)
    {
        if (furniture.Group == Furniture.PcGroup && furniture.Table != null) return true;       // masanın üstü

        Vector3 size = furniture.Item.Size;
        Transform place = furniture.transform;
        if (!OfficeGrid.Contains(place.position)) return false;

        // Zemine değmemesi için kutu biraz küçültülür.
        Vector3 center = place.position + Vector3.up * (size.y * 0.5f);
        foreach (Collider hit in Physics.OverlapBox(center, size * 0.5f - Vector3.one * 0.02f, place.rotation, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            var other = hit.GetComponent<Furniture>();
            if (other == null || !SameWorkplace(furniture, other)) return false;
        }

        // Karakterlerin collider'ı yok, bu yüzden ayrıca bakılır.
        var bounds = new Bounds(Vector3.zero, size);
        foreach (NavMeshAgent agent in agents)
        {
            if (agent == null) continue;
            Vector3 local = Quaternion.Inverse(place.rotation) * (agent.transform.position - center);
            local.y = 0f;
            if (bounds.SqrDistance(local) < agent.radius * agent.radius) return false;
        }
        return true;
    }

    // Kendi masası ve yerine geçilen eşya engel sayılmaz
    bool SameWorkplace(Furniture furniture, Furniture other)
    {
        if (replaced != null && (other == replaced || other.Table == replaced)) return true;
        return furniture.Table != null && (other == furniture.Table || other.Table == furniture.Table);
    }
}
