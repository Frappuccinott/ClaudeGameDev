using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Market ve inşaat modu: satın alınan eşya ızgara üzerinde gezer, sol tıkla yerleşir.
/// Sahneye elle eklemek gerekmez, PointerInput olan her sahnede kendini kurar.
/// İnşaat sırasında karakter yürümez, sürükleyerek kamera döndürme çalışmaya devam eder.
/// </summary>
public class BuildMode : MonoBehaviour
{
    static readonly Color GridColor = new Color(1f, 1f, 1f, 0.45f);
    static readonly Color ValidColor = new Color(0.3f, 1f, 0.4f, 0.6f);
    static readonly Color InvalidColor = new Color(1f, 0.25f, 0.2f, 0.6f);

    Camera worldCamera;
    StartGate.LayoutSpawner office;
    PointerInput pointer;
    BuildUI ui;
    Material furnitureMaterial;
    GameObject grid;
    GameObject ghost;
    Material ghostMaterial;
    NavMeshAgent[] agents;
    ClickToMove[] movers;

    FurnitureItem activeItem;
    bool rotated;
    bool canPlace;

    // Oyunun tek parası GameState'te. GameManager olmayan sahnede (Office) market kendi parasıyla denenir.
    static StartGate.GameState State => StartGate.GameManager.Instance != null ? StartGate.GameManager.Instance.State : null;
    int ownMoney = FurnitureCatalog.StartingMoney;
    int shownMoney, shownTeam;
    StartGate.GameState shownState;

    public int Money => State != null ? Mathf.FloorToInt(State.Money) : ownMoney;
    public event Action<int> MoneyChanged;
    public bool IsBuilding => activeItem != null;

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
        furnitureMaterial = Resources.Load<Material>("Build/Furniture");
        var overlayMaterial = Resources.Load<Material>("Build/Overlay");

        grid = new GameObject("Grid");
        grid.transform.SetParent(transform, false);
        grid.AddComponent<MeshFilter>().mesh = OfficeGrid.CreateLineMesh();
        var gridRenderer = grid.AddComponent<MeshRenderer>();
        gridRenderer.material = overlayMaterial;
        gridRenderer.material.color = GridColor;
        grid.SetActive(false);

        ghost = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ghost.name = "Ghost";
        ghost.GetComponent<Collider>().enabled = false;
        ghost.transform.SetParent(transform, false);
        var ghostRenderer = ghost.GetComponent<Renderer>();
        ghostRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        ghostRenderer.material = overlayMaterial;
        ghostMaterial = ghostRenderer.material;
        ghost.SetActive(false);

        ui = gameObject.AddComponent<BuildUI>();
        ui.CanBuy = item => !item.IsUpgrade || office != null && office.DeskToUpgrade(item.Name) >= 0;
        ui.Create();
        ui.BuyRequested += Buy;
        ui.CancelRequested += Cancel;
        ui.SetMoney(Money);
    }

    void Update()
    {
        if (State != shownState)
        {
            if (shownState != null) Clear();
            shownState = State;
        }

        int team = State != null ? State.TeamSize : 1;
        if (Money != shownMoney || team != shownTeam)       // oyun gelir getirdikçe ve ekip büyüdükçe kartlar açılır
        {
            shownMoney = Money;
            shownTeam = team;
            ShowMoney();
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (IsBuilding) Cancel();
                else ui.CloseMarket();
            }
            if (keyboard.rKey.wasPressedThisFrame) Rotate();
        }

        Mouse mouse = Mouse.current;
        if (!IsBuilding || mouse == null) return;
        if (mouse.rightButton.wasPressedThisFrame) Rotate();
        MoveGhost(mouse.position.ReadValue());
    }

    void Buy(FurnitureItem item)
    {
        if (IsBuilding || Money < item.Price) return;

        // Bilgisayar, sandalye ve masa ızgaraya konmaz, ofisteki en eskisinin yerine geçer.
        if (item.IsUpgrade)
        {
            if (office == null || !office.Upgrade(item.Name)) return;
            ChangeMoney(-item.Price);
            ui.CloseMarket();
            return;
        }

        ChangeMoney(-item.Price);
        activeItem = item;
        rotated = false;
        agents = FindObjectsByType<NavMeshAgent>();
        movers = FindObjectsByType<ClickToMove>();
        foreach (ClickToMove mover in movers) mover.enabled = false;
        pointer.Clicked += Place;

        ghost.transform.localScale = item.Size;
        grid.SetActive(true);
        ghost.SetActive(true);
        ui.ShowBuildMode(item);
        MoveGhost(new Vector2(Screen.width, Screen.height) * 0.5f);
    }

    /// <summary>Yerleştirmeden vazgeçer, ödenen para geri gelir.</summary>
    void Cancel()
    {
        if (!IsBuilding) return;
        ChangeMoney(activeItem.Price);
        Exit();
    }

    /// <summary>Yeni oyun: alınmış eşyalar kalkar.</summary>
    void Clear()
    {
        if (IsBuilding) Exit();
        foreach (NavMeshObstacle furniture in GetComponentsInChildren<NavMeshObstacle>()) Destroy(furniture.gameObject);
    }

    void Rotate()
    {
        if (IsBuilding) rotated = !rotated;
    }

    void Place(Vector2 screenPosition)
    {
        if (!IsBuilding) return;
        MoveGhost(screenPosition);
        if (!canPlace) return;

        CreateFurniture(activeItem, ghost.transform.position, ghost.transform.rotation);
        Exit();
    }

    void Exit()
    {
        activeItem = null;
        pointer.Clicked -= Place;
        foreach (ClickToMove mover in movers)
        {
            if (mover != null) mover.enabled = true;
        }
        grid.SetActive(false);
        ghost.SetActive(false);
        ui.ShowNormalMode();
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

    void MoveGhost(Vector2 screenPosition)
    {
        Ray ray = worldCamera.ScreenPointToRay(screenPosition);
        if (new Plane(Vector3.up, Vector3.zero).Raycast(ray, out float distance))
        {
            Vector2Int cells = rotated ? new Vector2Int(activeItem.Cells.y, activeItem.Cells.x) : activeItem.Cells;
            Vector3 position = OfficeGrid.Snap(ray.GetPoint(distance), cells);
            position.y = activeItem.Height * 0.5f;
            ghost.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, rotated ? 90f : 0f, 0f));
            canPlace = IsFree(position, ghost.transform.rotation, activeItem.Size);
        }
        else
        {
            canPlace = false;
        }
        ghostMaterial.color = canPlace ? ValidColor : InvalidColor;
    }

    bool IsFree(Vector3 center, Quaternion rotation, Vector3 size)
    {
        // Zemine değmemesi için kutu biraz küçültülür.
        Vector3 halfExtents = size * 0.5f - Vector3.one * 0.02f;
        if (Physics.CheckBox(center, halfExtents, rotation, Physics.AllLayers, QueryTriggerInteraction.Ignore)) return false;

        // Karakterlerin collider'ı yok, bu yüzden ayrıca bakılır.
        var bounds = new Bounds(Vector3.zero, size);
        foreach (NavMeshAgent agent in agents)
        {
            if (agent == null) continue;
            Vector3 local = Quaternion.Inverse(rotation) * (agent.transform.position - center);
            local.y = 0f;
            if (bounds.SqrDistance(local) < agent.radius * agent.radius) return false;
        }
        return true;
    }

    void CreateFurniture(FurnitureItem item, Vector3 center, Quaternion rotation)
    {
        GameObject furniture = GameObject.CreatePrimitive(PrimitiveType.Cube);
        furniture.name = item.Name;
        furniture.transform.SetParent(transform, false);
        furniture.transform.SetPositionAndRotation(center, rotation);
        furniture.transform.localScale = item.Size;

        var furnitureRenderer = furniture.GetComponent<Renderer>();
        furnitureRenderer.material = furnitureMaterial;
        furnitureRenderer.material.color = item.Color;
        StartGate.ShopModels.Dress(furniture, item.Name);                          // küp gizlenir, yerine model gelir

        // Karakter eşyanın içinden geçmesin, etrafından dolaşsın.
        var obstacle = furniture.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.center = Vector3.zero;
        obstacle.size = Vector3.one;
        obstacle.carving = true;

        if (item.EmitsLight)
        {
            var lamp = new GameObject("Light").AddComponent<Light>();
            lamp.transform.position = center + Vector3.up * (item.Height * 0.5f + 0.3f);
            lamp.transform.SetParent(furniture.transform, true);
            lamp.type = LightType.Point;
            lamp.color = item.Color;
            lamp.range = 5f;
            lamp.intensity = 6f;
        }

        Physics.SyncTransforms();
    }
}
