# Frontend Design Brief: TaskMaster Workshop Demo

## Design Overview
Create a clean, functional desktop interface that prioritizes clarity and immediate visual feedback. The design should feel like a developer tool - straightforward, efficient, and focused on functionality over aesthetics.

## Visual Identity

### Design Principles
- **Clarity First**: Every element should have an obvious purpose
- **Developer-Friendly**: Look like a tool built by developers, for developers
- **Instant Feedback**: Every action should have immediate visual response
- **Minimal Distraction**: No unnecessary animations or decorative elements

### Color Palette
```css
/* Primary Colors */
--primary-blue: #3B82F6;      /* Action buttons */
--success-green: #10B981;     /* Connected status, success states */
--danger-red: #EF4444;        /* Delete actions, disconnected status */

/* Neutral Colors */
--white: #FFFFFF;             /* Background */
--light-gray: #F3F4F6;        /* Card backgrounds */
--mid-gray: #9CA3AF;          /* Secondary text, borders */
--dark-gray: #374151;         /* Primary text */
--black: #111827;             /* Headers */

/* State Colors */
--completed: #6B7280;         /* Completed task text */
--hover: #EFF6FF;            /* Hover state background */
```

### Typography
```css
/* Font Stack */
font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 
             'Helvetica Neue', Arial, sans-serif;

/* Type Scale */
--text-xs: 12px;     /* Timestamps */
--text-sm: 14px;     /* Secondary text */
--text-base: 16px;   /* Body text, inputs */
--text-lg: 18px;     /* Task titles */
--text-xl: 24px;     /* Page header */

/* Font Weights */
--font-normal: 400;   /* Body text */
--font-medium: 500;   /* Buttons */
--font-semibold: 600; /* Headers */
```

## Layout Structure

### Page Container
- **Width**: Fixed 1024px
- **Margin**: 0 auto (centered)
- **Padding**: 32px vertical, 24px horizontal
- **Background**: White (#FFFFFF)

### Grid System
```
┌──────────────────────────────────────┐
│ Header (Full Width)                  │ 80px height
├──────────────────────────────────────┤
│ Add Task Form (Full Width)           │ 200px height
├──────────────────────────────────────┤
│ Task List (Full Width)               │ Flexible height
│ ┌──────────────────────────────────┐ │
│ │ Task Card                        │ │ 
│ └──────────────────────────────────┘ │
│ ┌──────────────────────────────────┐ │
│ │ Task Card                        │ │
│ └──────────────────────────────────┘ │
└──────────────────────────────────────┘
```

## Component Specifications

### Header
```
Height: 80px
Background: White
Border-bottom: 1px solid #E5E7EB
Padding: 24px

Content:
┌─────────────────────────────────────────────┐
│ TaskMaster Workshop Demo        API: 🟢     │
│ (24px, semibold, #111827)      (14px)       │
└─────────────────────────────────────────────┘

API Status States:
- Connected: "API: 🟢 Connected" (green text)
- Disconnected: "API: 🔴 Disconnected" (red text)
- Checking: "API: ⏳ Checking..." (gray text)
```

### Add Task Form
```
Background: #F9FAFB
Border: 1px solid #E5E7EB
Border-radius: 8px
Padding: 24px
Margin-bottom: 24px

Layout:
┌─────────────────────────────────────────────┐
│ Add New Task (18px, medium, #374151)        │
│                                              │
│ Title *                                      │
│ ┌──────────────────────────────────────┐    │
│ │                                      │    │ 40px height
│ └──────────────────────────────────────┘    │
│                                              │
│ Description                                  │
│ ┌──────────────────────────────────────┐    │
│ │                                      │    │ 60px height
│ └──────────────────────────────────────┘    │
│                                              │
│ [Add Task]                                   │ 40px height
└─────────────────────────────────────────────┘
```

### Input Fields
```css
/* Text Input */
height: 40px;
padding: 8px 12px;
border: 1px solid #D1D5DB;
border-radius: 6px;
font-size: 16px;
background: white;

/* Focus State */
border-color: #3B82F6;
outline: 2px solid transparent;
box-shadow: 0 0 0 3px rgba(59, 130, 246, 0.1);

/* Error State */
border-color: #EF4444;
background: #FEF2F2;
```

### Buttons
```css
/* Primary Button (Add Task) */
height: 40px;
padding: 0 24px;
background: #3B82F6;
color: white;
border-radius: 6px;
font-weight: 500;
font-size: 16px;
cursor: pointer;

/* Hover */
background: #2563EB;

/* Disabled */
background: #9CA3AF;
cursor: not-allowed;

/* Delete Button */
height: 32px;
padding: 0 16px;
background: transparent;
color: #EF4444;
border: 1px solid #EF4444;
border-radius: 4px;
font-size: 14px;

/* Delete Hover */
background: #EF4444;
color: white;
```

### Task Cards
```
Background: white
Border: 1px solid #E5E7EB
Border-radius: 8px
Padding: 16px
Margin-bottom: 12px
Min-height: 80px

Layout:
┌─────────────────────────────────────────────┐
│ ☐ Task Title                      [Delete]  │
│    Description text if present...           │
│    Created: 2 hours ago                     │
└─────────────────────────────────────────────┘

Hover State:
background: #F9FAFB;
border-color: #D1D5DB;
```

### Checkbox Design
```css
/* Checkbox */
width: 20px;
height: 20px;
border: 2px solid #D1D5DB;
border-radius: 4px;
margin-right: 12px;
cursor: pointer;

/* Checked */
background: #3B82F6;
border-color: #3B82F6;
/* White checkmark icon inside */

/* Hover */
border-color: #3B82F6;
```

### Task States

#### Active Task
- Title: 18px, normal weight, #111827
- Description: 14px, normal weight, #6B7280
- Timestamp: 12px, normal weight, #9CA3AF

#### Completed Task
- Title: 18px, normal weight, #6B7280, text-decoration: line-through
- Description: 14px, normal weight, #9CA3AF
- Timestamp: 12px, normal weight, #9CA3AF
- Overall opacity: 0.7

### Empty State
```
Height: 200px
Display: Centered content
Text: "No tasks yet. Create your first task above!"
Color: #9CA3AF
Font-size: 16px
```

### Loading State
```
/* Global Loading Overlay */
Position: Fixed over entire container
Background: rgba(255, 255, 255, 0.9)
Content: "Loading..." text or simple spinner
Color: #6B7280
Font-size: 16px
```

## Interaction States

### Visual Feedback Timeline
1. **User clicks action** → Immediate visual change
2. **API call in progress** → Loading indicator appears
3. **Success** → Update UI with new data
4. **Error** → Show error message, revert UI

### Hover States
- **Buttons**: Darken background color
- **Task cards**: Light background tint
- **Checkbox**: Show border color change
- **Delete button**: Fill with red background

### Focus States
- **Inputs**: Blue border with subtle shadow
- **Buttons**: Blue outline (for keyboard navigation)
- **Checkboxes**: Blue outline

### Disabled States
- **Buttons**: Gray background, reduced opacity (0.5)
- **Inputs**: Gray background, reduced opacity
- **Entire form**: During submission

## Spacing System
```css
/* Consistent spacing units */
--space-xs: 4px;
--space-sm: 8px;
--space-md: 12px;
--space-lg: 16px;
--space-xl: 24px;
--space-2xl: 32px;
```

### Applied Spacing
- Between header sections: 24px
- Between form fields: 16px
- Between task cards: 12px
- Card internal padding: 16px
- Button padding: 24px horizontal

## Error Handling Display

### Form Validation Errors
```
Position: Below input field
Color: #EF4444
Font-size: 14px
Margin-top: 4px
Example: "Title is required"
```

### API Error Messages
```
Position: Below form or as alert()
Background: #FEF2F2
Border: 1px solid #EF4444
Color: #991B1B
Padding: 12px
Border-radius: 6px
Example: "Failed to create task. Please try again."
```

## Responsive Behavior
**None required** - Fixed 1024px width, desktop only

## Accessibility Considerations
- **Color Contrast**: All text meets WCAG AA standards
- **Focus Indicators**: Visible for keyboard navigation
- **Labels**: All form inputs have associated labels
- **Semantic HTML**: Use proper heading hierarchy
- **ARIA Labels**: On icon-only buttons (delete)

## Implementation Notes

### CSS Architecture
```css
/* Simple, flat CSS structure */
.container { }
.header { }
.api-status { }
.add-form { }
.task-list { }
.task-card { }
.task-card--completed { }
```

### State Classes
- `.is-loading` - Shows loading state
- `.is-disabled` - Disables interaction
- `.is-completed` - Completed task styling
- `.has-error` - Error state styling

### Animation Guidelines
- **No animations** for simplicity
- Instant state changes
- Use `transition: none` if framework adds defaults

## Design Deliverables Checklist
- ✅ Fixed desktop layout (1024px)
- ✅ Header with API status
- ✅ Add task form (always visible)
- ✅ Task list with cards
- ✅ Active/completed task states
- ✅ Delete buttons
- ✅ Checkbox toggles
- ✅ Basic loading indicator
- ✅ Error message display
- ✅ Empty state message

## Summary
This design prioritizes **functional clarity** over visual polish. It should look like a competent developer tool that workshop participants can immediately understand and use to validate their API endpoints. The visual design is intentionally minimal to keep implementation time under 6 hours while maintaining professional appearance.