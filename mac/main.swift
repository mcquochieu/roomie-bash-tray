import Cocoa
import ApplicationServices

struct Gate {
    var bash = false
    var task = false
    var continuous = false
    var paused = false
    mutating func sent(_ isTask: Bool) { if isTask { task = false } }
    func allows(_ isTask: Bool) -> Bool { !paused && (isTask ? (task || continuous) : bash) }
}
if CommandLine.arguments.contains("--test") {
    var g = Gate()
    precondition(!g.allows(true))
    g.task = true
    g.bash = true
    g.sent(false)
    precondition(g.allows(true))
    g.sent(true)
    precondition(!g.allows(true) && g.allows(false))
    g.continuous = true
    g.sent(true)
    precondition(g.allows(true))
    g.paused = true
    precondition(!g.allows(true) && !g.allows(false))
    g.paused = false
    precondition(g.allows(true))
    g.continuous = false
    precondition(!g.allows(true))
    exit(0)
}

typealias AX = AXUIElement
func attr(_ node: AX, _ key: String) -> CFTypeRef? {
    var value: CFTypeRef?
    AXUIElementCopyAttributeValue(node, key as CFString, &value)
    return value
}
func label(_ node: AX) -> String {
    for key in ["AXTitle", "AXValue", "AXDescription"] {
        if let s = attr(node,key) as? String, !s.isEmpty { return s }
    }
    return ""
}
func children(_ node: AX) -> [AX] { attr(node,"AXChildren") as? [AX] ?? [] }

class Controller: NSObject {
    let bar = NSStatusBar.system.statusItem(withLength: NSStatusItem.variableLength)
    let menu = NSMenu()
    let status = NSMenuItem()
    var gate = Gate()
    var target: URL?
    var last: AX?
    var count = UserDefaults.standard.integer(forKey:"clicks")
    var bashItem = NSMenuItem()
    var taskItem = NSMenuItem()
    var repeatItem = NSMenuItem()
    var locked = false
    var inactive = false
    var asleep = false
    func syncPause() {
        gate.paused = locked || inactive || asleep
        refresh(gate.paused ? "Tạm dừng theo phiên máy" : "Đã trở lại phiên làm việc")
    }
    @objc func changed(_ note: Notification) {
        switch note.name {
        case NSWorkspace.sessionDidResignActiveNotification: inactive = true
        case NSWorkspace.sessionDidBecomeActiveNotification: inactive = false
        case NSWorkspace.willSleepNotification: asleep = true
        case NSWorkspace.didWakeNotification: asleep = false
        case Notification.Name("com.apple.screenIsLocked"): locked = true
        case Notification.Name("com.apple.screenIsUnlocked"): locked = false
        default: return
        }
        syncPause()
    }
    func item(_ title: String, _ action: Selector) -> NSMenuItem {
        let i = menu.addItem(withTitle:title,action:action,keyEquivalent:"")
        i.target = self
        return i
    }
    override init() {
        super.init()
        menu.addItem(status)
        for name in [NSWorkspace.sessionDidResignActiveNotification, NSWorkspace.sessionDidBecomeActiveNotification, NSWorkspace.willSleepNotification, NSWorkspace.didWakeNotification] {
            NSWorkspace.shared.notificationCenter.addObserver(self,selector:#selector(changed(_:)),name:name,object:nil)
        }
        for name in ["com.apple.screenIsLocked","com.apple.screenIsUnlocked"] {
            DistributedNotificationCenter.default().addObserver(self,selector:#selector(changed(_:)),name:Notification.Name(name),object:nil)
        }
        repeatItem = item("Codex Task • liên tục", #selector(toggleRepeat))
        _ = item("Chọn ứng dụng RoomieHome…", #selector(selectApp))
        taskItem = item("Codex Task • một lần", #selector(toggleTask))
        bashItem = item("Bash • liên tục", #selector(toggleBash))
        _ = item("Thoát", #selector(quit))
        bar.menu = menu
        refresh("Chọn RoomieHome trước khi bật")
        Timer.scheduledTimer(withTimeInterval:1.5,repeats:true) { [weak self] _ in self?.scan() }
    }
    func refresh(_ text: String) {
        status.title = text + " • " + String(count) + " lần"
        repeatItem.state = gate.continuous ? .on : .off
        taskItem.state = gate.task ? .on : .off
        bashItem.state = gate.bash ? .on : .off
        bar.button?.title = gate.paused ? "RMH ⏸" : gate.continuous ? "RMH ∞" : gate.task ? "RMH ①" : (gate.bash ? "RMH B" : "RMH")
    }
    @objc func quit() { NSApp.terminate(nil) }
    @objc func selectApp() {
        let panel = NSOpenPanel()
        panel.directoryURL = URL(fileURLWithPath:"/Applications")
        panel.allowedFileTypes = ["app"]
        if panel.runModal() == .OK, let url = panel.url {
            target = url.resolvingSymlinksInPath()
            gate = Gate()
            syncPause()
            refresh(url.lastPathComponent)
        }
    }
    func confirm(_ task: Bool, repeating: Bool = false) -> Bool {
        guard target != nil else { refresh("Hãy chọn RoomieHome"); return false }
        guard AXIsProcessTrusted() else { refresh("Cấp quyền Trợ năng cho RMH"); return false }
        let alert = NSAlert()
        alert.messageText = repeating ? "Tự duyệt mọi Codex Task hiển thị đến khi tắt hoặc thoát RMH, kể cả khi chuyển dự án?" : task ? "Duyệt Codex Task tiếp theo một lần?" : "Tự duyệt Bash liên tục đến khi tắt?"
        alert.informativeText = "Tác vụ có thể xóa hoặc gửi dữ liệu. Chỉ bật khi tin tưởng cuộc trò chuyện."
        alert.addButton(withTitle:"Hủy")
        alert.addButton(withTitle:"Bật")
        return alert.runModal() == .alertSecondButtonReturn
    }
    @objc func toggleRepeat() {
        if gate.continuous { gate.continuous = false }
        else if confirm(true, repeating:true) { gate.task = false; gate.continuous = true }
        refresh(gate.continuous ? "Codex Task liên tục đang bật" : "Codex Task liên tục tắt")
    }
    @objc func toggleTask() {
        if gate.continuous { refresh("Tắt chế độ liên tục trước"); return }
        gate.task = !gate.task && confirm(true)
        refresh(gate.task ? "Chờ một Codex Task" : "Codex Task tắt")
    }
    @objc func toggleBash() {
        gate.bash = !gate.bash && confirm(false)
        refresh(gate.bash ? "Bash bật" : "Bash tắt")
    }
    func scan() {
        guard !gate.paused, gate.task || gate.continuous || gate.bash, let url = target else { return }
        guard let app = NSWorkspace.shared.runningApplications.first(where: {
            $0.bundleURL?.resolvingSymlinksInPath() == url
        }) else { refresh("Đang chờ RoomieHome"); return }
        let root = AXUIElementCreateApplication(app.processIdentifier)
        let wins = (attr(root,"AXWindows") as? [AX] ?? []).filter {
            label($0) == "RoomieHome — DOHAGI TECH" && attr($0,"AXMinimized") as? Bool != true
        }
        guard wins.count == 1 else { refresh("Chưa nhận diện cửa sổ"); return }
        var matches: [(AX,Bool)] = []
        var buttons: [AX] = []
        var remaining = 2500
        func walk(_ n: AX, _ depth: Int) -> [String] {
            remaining -= 1
            guard remaining > 0, depth < 60 else { return [] }
            let role = attr(n,"AXRole") as? String
            if role == "AXButton" && label(n) == "Cho phép" { buttons.append(n) }
            if role == "AXButton" || role == "AXStaticText" { return [label(n)] }
            let start = buttons.count
            let nodes = children(n)
            let names = nodes.flatMap { walk($0,depth+1) }
            if role != "AXWindow" && role != "AXWebArea" && names.contains("Từ chối") {
                let t = names.contains("Em xin phép dùng Codex Task")
                let b = names.contains("Em xin phép dùng Bash")
                if t != b {
                    if buttons.count == start + 1 && !matches.contains(where: { CFEqual($0.0,buttons[start]) }) {
                        matches.append((buttons[start],t))
                    }
                }
            }
            return names
        }
        _ = walk(wins[0],0)
        guard remaining > 0, buttons.count == 1, matches.count == 1 else { refresh("Đang chờ yêu cầu rõ ràng"); return }
        let (button,task) = matches[0]
        guard gate.allows(task), attr(button,"AXEnabled") as? Bool == true else { return }
        if let old = last, CFEqual(old,button) { return }
        guard gate.allows(task), let session = CGSessionCopyCurrentDictionary() as? [String:Any],
              session["CGSSessionScreenIsLocked"] as? Bool != true,
              session[kCGSessionOnConsoleKey as String] as? Bool == true else { return }
        let result = AXUIElementPerformAction(button,"AXPress" as CFString)
        if result == .success {
            gate.sent(task)
            last = button
            count += 1
            UserDefaults.standard.set(count,forKey:"clicks")
            refresh("Đã gửi thao tác Cho phép")
        } else { refresh("Không bấm được") }
    }
}
let app = NSApplication.shared
app.setActivationPolicy(.accessory)
let controller = Controller()
app.run()
