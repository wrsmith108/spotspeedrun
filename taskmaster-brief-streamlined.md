# UX Concept Brief: TaskMaster Workshop Demo Interface (Streamlined)

## Project Overview
Create a simple desktop-only web interface for the TaskMaster API to demonstrate CRUD operations during the agentic engineering workshop. This interface serves as a visual validation tool to ensure the API endpoints work correctly and provide participants with immediate visual feedback.

## Target Users
- **Workshop Participants**: Need to see their API working with real data
- **Workshop Instructors**: Need to demonstrate complete CRUD operations visually

## Core User Stories

### Epic 1: Task Viewing
As a workshop participant  
I want to see all my tasks in a clean list  
So that I can verify my GET endpoint is working correctly

**Acceptance Criteria:**
- Display all tasks in a scrollable list
- Show task title, description, and completion status
- Show created timestamp
- Display "No tasks" when list is empty

### Epic 2: Task Creation
As a workshop participant  
I want to create new tasks quickly  
So that I can test my POST endpoint

**Acceptance Criteria:**
- Simple form with title (required) and description (optional)
- Basic success/error feedback
- Form clears on successful submission
- New task appears immediately in list

### Epic 3: Task Completion Toggle
As a workshop participant  
I want to toggle task completion status  
So that I can test my PATCH endpoint

**Acceptance Criteria:**
- One-click checkbox to toggle completion
- Visual indication of completed tasks (strikethrough)
- Immediate UI update

### Epic 4: Task Deletion
As a workshop participant  
I want to delete tasks  
So that I can test my DELETE endpoint

**Acceptance Criteria:**
- Single-click delete button (no confirmation)
- Immediate removal from list
- Basic error handling if deletion fails

## Page Structure (Desktop Only - 1024px+)

### Fixed Layout - Single Page
```
Header
├── App Title: "TaskMaster Workshop Demo"
└── API Status Indicator (🟢 Connected / 🔴 Disconnected)

Main Content
├── Add Task Section (Always Visible)
│   ├── Title Input (required)
│   ├── Description Input (optional)
│   └── Add Task Button
│
└── Task List
    ├── Task Count: "X tasks"
    └── Task Items (for each task)
        ├── Checkbox (completion toggle)
        ├── Task Title
        ├── Description (if exists)
        ├── Created timestamp
        └── Delete Button
```

## Detailed UI Requirements

### Task Display
```
Active Task:
┌─────────────────────────────────────────────┐
│ ☐ Task Title                        [Delete] │
│   Description text here...                   │
│   Created: 2 hours ago                       │
└─────────────────────────────────────────────┘

Completed Task:
┌─────────────────────────────────────────────┐
│ ☑ Task Title (strikethrough)        [Delete] │
│   Description text here...                   │
│   Created: 2 hours ago                       │
└─────────────────────────────────────────────┘
```

### Add Task Form (Always Visible)
```
┌─────────────────────────────────────────────┐
│ Add New Task                                 │
├─────────────────────────────────────────────┤
│ Title* [________________________]           │
│ Description [___________________]           │
│ [Add Task]                                  │
└─────────────────────────────────────────────┘
```

## Expected Behavior & Interactions

### Core Interactions
1. **Load Tasks**: On page load, fetch all tasks from `/api/tasks`
2. **Add Task**: Form submission posts to `/api/tasks`, adds to list
3. **Toggle Complete**: Click checkbox, PATCH to `/api/tasks/{id}` with updated status
4. **Delete Task**: Click delete → DELETE `/api/tasks/{id}` (no confirmation)

### Form Validation
- **Title**: Required, max 200 characters
- **Description**: Optional, max 1000 characters

### Error Handling (Simplified)
- **API Errors**: Display message below form or use `alert()`
- **Network Errors**: Show "API Disconnected" status
- **Console Logging**: Detailed errors logged for debugging

### Loading States (Minimal)
- **Global spinner** or "Loading..." text during operations
- **Disable form** while submitting

## Visual Design (Simplified)

### Basic Styling
- **Font**: System default (no custom fonts)
- **Colors**: 
  - Primary: Blue for buttons
  - Success: Green for connected status
  - Error: Red for disconnected status
  - Completed tasks: Gray text with strikethrough
- **Layout**: Fixed width container (1024px), centered
- **No animations or transitions**

## API Integration Points

### Required Endpoints
```
GET    /api/tasks       // Fetch all tasks
POST   /api/tasks       // Create new task
PATCH  /api/tasks/{id}  // Update task (completion status only)
DELETE /api/tasks/{id}  // Delete task
```

### Data Structure (Simplified)
```javascript
// Task Object
{
  id: number,
  title: string,
  description?: string,
  isCompleted: boolean,
  createdAt: string // ISO date
}

// API Responses
GET /api/tasks: Task[]
POST /api/tasks: Task
PATCH /api/tasks/{id}: Task
DELETE /api/tasks/{id}: 204 No Content
```

### Error Response Format
```javascript
{
  error: string,
  message: string
}
```

## Success Criteria

### Functional Requirements
- ✅ All CRUD operations work correctly
- ✅ Real-time UI updates after API calls
- ✅ Basic error display
- ✅ Form validation for required fields

### User Experience Requirements
- ✅ Single-click actions for all operations
- ✅ Clear visual feedback for completed tasks
- ✅ API connection status always visible
- ✅ Console logging for debugging

## Development Notes

### Recommended Simple Stack
- **Plain React** (no TypeScript)
- **Basic CSS** or inline styles
- **Native fetch()** for API calls
- **Single component architecture** (`App.jsx`)

### Component Structure (Single File)
```javascript
// App.jsx - Contains everything
- State: tasks array, loading state, API status
- Effects: Initial load, API health check
- Functions: addTask, toggleTask, deleteTask
- Render: Form, task list, status indicator
```

### Mock Data for Development
```javascript
const mockTasks = [
  {
    id: 1,
    title: "Complete workshop setup",
    description: "Install VS Code and .NET SDK",
    isCompleted: true,
    createdAt: "2025-01-15T10:00:00Z"
  },
  {
    id: 2,
    title: "Build TaskMaster API",
    description: "Create CRUD endpoints",
    isCompleted: false,
    createdAt: "2025-01-15T11:00:00Z"
  }
];
```

## What We Cut (For Reference)
- ❌ Responsive design (mobile/tablet)
- ❌ Categories and due dates
- ❌ Full edit capability
- ❌ Filtering, sorting, and search
- ❌ Loading skeletons and optimistic updates
- ❌ Confirmation dialogs
- ❌ Toast notifications
- ❌ Collapsible sections
- ❌ Keyboard navigation
- ❌ Touch gestures

## Time Estimate
**4-6 hours** for complete implementation with basic testing

## One-Line Mission
A desktop-only, single-page task list that validates all CRUD operations with minimal UI complexity - just add, complete, and delete tasks with basic error handling.