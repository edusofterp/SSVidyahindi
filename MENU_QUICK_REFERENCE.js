/* ============================================
   DYNAMIC MENU - QUICK REFERENCE GUIDE
   ============================================ */

// ============================================
// 1. DEBUG MODE (Testing के लिए)
// ============================================

// File: MasterPage.master (Line ~2270)
var FORCE_REFRESH_MENU = false;  // Set to TRUE to always fetch fresh data

// TRUE करने से:
// ✓ हर बार server से fresh data आएगा
// ✓ Cache ignore होगा
// ✓ Menu changes तुरंत दिखेंगे

// FALSE करने से:
// ✓ Cache use होगा (faster loading)
// ✓ Server load कम होगा
// ✓ Production के लिए recommended


// ============================================
// 2. CLEAR CACHE (JavaScript से)
// ============================================

// Browser console में run करें:
sessionStorage.removeItem("menuaccess");
location.reload();

// या पूरा sessionStorage clear करने के लिए:
sessionStorage.clear();
location.reload();


// ============================================
// 3. MENU DATA STRUCTURE (Database से)
// ============================================

/* Expected JSON Structure:
{
  "menuTree": [
    [  // First Menu (mainul)
      {
        "Menu_ID": 1,
        "Menu_Name": "Masters",
        "Url": null,
        "Color": "#ffffff",
        "Parent_Menu_Id": 0,
        "Children": [
          {
            "Menu_ID": 2,
            "Menu_Name": "Academic Year",
            "Url": "../Master/CompanyMaster.aspx",
            "Color": "Red",
            "Parent_Menu_Id": 1,
            "Children": []
          }
        ]
      }
    ],
    [  // Second Menu (Ul1) - Optional
      // Similar structure
    ]
  ]
}
*/


// ============================================
// 4. CONSOLE COMMANDS (Debugging के लिए)
// ============================================

// Menu data देखें:
console.log(JSON.parse(sessionStorage.getItem("menuaccess")));

// Menu manually render करें:
GetMenuDetails11();

// Specific element check करें:
console.log(document.getElementById("mainul"));
console.log(document.getElementById("Ul1"));


// ============================================
// 5. COMMON CSS CLASSES
// ============================================

/*
Top Level Menu:
- nav-item dropdown
- nav-link dropdown-toggle

Submenu (Level 1):
- dropdown-menu

Submenu (Level 2+):
- dropdown-menu subleftside

Individual Menu Item:
- dropdown (if has children)
- (no class if leaf node)
*/


// ============================================
// 6. TROUBLESHOOTING CHECKLIST
// ============================================

/*
☐ Check console for errors
☐ Verify AJAX call succeeded (Network tab)
☐ Check database stored procedure returns data
☐ Verify mainul element exists in HTML
☐ Check CSS classes are defined
☐ Clear sessionStorage and retry
☐ Set FORCE_REFRESH_MENU = true temporarily
☐ Check browser compatibility (Bootstrap version)
*/


// ============================================
// 7. PERFORMANCE MONITORING
// ============================================

// Page load time check करें:
console.time("MenuLoad");
GetMenuDetails11();
// After menu loads:
console.timeEnd("MenuLoad");

// AJAX call time:
// Network tab में "GetMenuAccessDetails11" call की timing देखें


// ============================================
// 8. SQL QUERY EXAMPLE (Database में)
// ============================================

/*
-- Menu structure verify करने के लिए:
SELECT 
    Menu_ID,
    Menu_Name,
    Url,
    Color,
    parent_Menu_Id,
    Srno
FROM tblMenuMaster  -- Your table name
WHERE UserID = @UserID
ORDER BY Srno, parent_Menu_Id, Menu_ID

-- Hierarchical view:
WITH MenuHierarchy AS (
    SELECT 
        Menu_ID,
        Menu_Name,
        parent_Menu_Id,
        0 AS Level,
        CAST(Menu_Name AS VARCHAR(MAX)) AS Path
    FROM tblMenuMaster
    WHERE parent_Menu_Id = 0
    
    UNION ALL
    
    SELECT 
        m.Menu_ID,
        m.Menu_Name,
        m.parent_Menu_Id,
        mh.Level + 1,
        mh.Path + ' > ' + m.Menu_Name
    FROM tblMenuMaster m
    INNER JOIN MenuHierarchy mh ON m.parent_Menu_Id = mh.Menu_ID
)
SELECT * FROM MenuHierarchy
ORDER BY Path;
*/


// ============================================
// 9. BROWSER COMPATIBILITY
// ============================================

/*
Required Features:
✓ sessionStorage API
✓ JSON.parse/stringify
✓ forEach (ES5)
✓ Template literals (ES6) - या string concatenation use करें
✓ Arrow functions (ES6) - या regular functions use करें

Minimum Browser Versions:
- Chrome 45+
- Firefox 40+
- Edge 12+
- Safari 9+
- IE 11 (with polyfills)
*/


// ============================================
// 10. TESTING SCENARIOS
// ============================================

/*
Test Case 1: First Load
1. Clear cache
2. Refresh page
3. Expected: Server call, menu renders

Test Case 2: Cached Load
1. Refresh page again
2. Expected: No server call, menu renders from cache

Test Case 3: Invalid Cache
1. Manually corrupt sessionStorage data
2. Refresh page
3. Expected: Auto-retry with fresh data

Test Case 4: No Menu Data
1. Database returns empty array
2. Expected: Warning in console, no crash

Test Case 5: Network Error
1. Disconnect network
2. Refresh page
3. Expected: Error alert, graceful failure
*/
