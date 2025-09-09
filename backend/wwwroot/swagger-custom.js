// TaskMaster Workshop Demo - Enhanced Swagger UI Interactivity

(function() {
    'use strict';
    
    let currentTasks = [];
    let isInitialized = false;
    
    // Initialize enhanced task management features
    function initializeTaskMaster() {
        if (isInitialized) return;
        isInitialized = true;
        
        console.log('Initializing TaskMaster UI...');
        
        // Auto-expand key endpoints
        autoExpandEndpoints();
        
        // Set up form placeholders
        enhanceFormFields();
        
        // Auto-load tasks on page load
        setTimeout(autoLoadTasks, 1500);
        
        // Monitor for API responses
        monitorApiResponses();
        
        // Add keyboard shortcuts
        addKeyboardShortcuts();
    }
    
    // Auto-expand POST and GET endpoints for task management
    function autoExpandEndpoints() {
        setTimeout(() => {
            // Expand POST /api/tasks (Add New Task form)
            const postEndpoint = document.querySelector('[data-path="/api/tasks"][data-method="post"]');
            if (postEndpoint && !postEndpoint.classList.contains('is-open')) {
                console.log('Expanding POST endpoint...');
                postEndpoint.click();
                
                // Auto-click "Try it out" for the form
                setTimeout(() => {
                    const tryItButton = postEndpoint.querySelector('.btn.try-out__btn');
                    if (tryItButton && tryItButton.textContent.includes('Try it out')) {
                        tryItButton.click();
                    }
                }, 300);
            }
            
            // Expand GET /api/tasks (Task List)
            const getEndpoint = document.querySelector('[data-path="/api/tasks"][data-method="get"]');
            if (getEndpoint && !getEndpoint.classList.contains('is-open')) {
                console.log('Expanding GET endpoint...');
                getEndpoint.click();
            }
            
        }, 800);
    }
    
    // Enhance form fields with proper placeholders
    function enhanceFormFields() {
        const observer = new MutationObserver(function(mutations) {
            mutations.forEach(function(mutation) {
                mutation.addedNodes.forEach(function(node) {
                    if (node.nodeType === 1) {
                        // Add placeholders to form inputs
                        const titleInputs = node.querySelectorAll('input[type="text"]');
                        titleInputs.forEach(input => {
                            const label = input.closest('tr')?.querySelector('.parameter__name')?.textContent;
                            if (label?.toLowerCase().includes('title')) {
                                input.placeholder = 'Enter task title';
                            }
                        });
                        
                        const textareas = node.querySelectorAll('textarea');
                        textareas.forEach(textarea => {
                            const label = textarea.closest('tr')?.querySelector('.parameter__name')?.textContent;
                            if (label?.toLowerCase().includes('description')) {
                                textarea.placeholder = 'Enter task description (optional)';
                            }
                        });
                        
                        // Change button text
                        const executeButtons = node.querySelectorAll('.btn.execute');
                        executeButtons.forEach(btn => {
                            if (btn.closest('.opblock-post')) {
                                btn.textContent = 'Add Task';
                            }
                        });
                    }
                });
            });
        });
        
        observer.observe(document.body, { childList: true, subtree: true });
    }
    
    // Auto-load tasks when page loads
    function autoLoadTasks() {
        const getEndpoint = document.querySelector('[data-path="/api/tasks"][data-method="get"]');
        if (getEndpoint) {
            // Click "Try it out" and then "Execute"
            const tryItButton = getEndpoint.querySelector('.btn.try-out__btn');
            if (tryItButton && tryItButton.textContent.includes('Try it out')) {
                tryItButton.click();
                
                setTimeout(() => {
                    const executeButton = getEndpoint.querySelector('.btn.execute');
                    if (executeButton) {
                        console.log('Auto-loading tasks...');
                        executeButton.click();
                    }
                }, 300);
            }
        }
    }
    
    // Monitor API responses and enhance task display
    function monitorApiResponses() {
        const observer = new MutationObserver(function(mutations) {
            mutations.forEach(function(mutation) {
                mutation.addedNodes.forEach(function(node) {
                    if (node.nodeType === 1) {
                        // Check for task list responses
                        const responseBody = node.querySelector('.response-col_description pre, .microlight');
                        if (responseBody) {
                            setTimeout(() => enhanceTaskDisplay(responseBody), 100);
                        }
                        
                        // Check for successful task creation
                        const statusCode = node.querySelector('.response-col_status');
                        if (statusCode && (statusCode.textContent.includes('201') || statusCode.textContent.includes('200'))) {
                            setTimeout(refreshTaskList, 1000);
                        }
                    }
                });
            });
        });
        
        observer.observe(document.body, { childList: true, subtree: true });
    }
    
    // Transform JSON task list into visual task cards
    function enhanceTaskDisplay(responseElement) {
        try {
            const responseText = responseElement.textContent;
            
            // Check if this looks like a task array response
            if (responseText.includes('"title"') && responseText.includes('"isCompleted"')) {
                const tasks = JSON.parse(responseText);
                
                if (Array.isArray(tasks)) {
                    currentTasks = tasks;
                    console.log('Rendering', tasks.length, 'tasks...');
                    renderTaskList(tasks, responseElement);
                }
            }
        } catch (error) {
            console.log('Not a task response, skipping enhancement');
        }
    }
    
    // Render task list as visual cards
    function renderTaskList(tasks, responseElement) {
        // Create task list container
        const taskContainer = document.createElement('div');
        taskContainer.className = 'task-list-container';
        taskContainer.innerHTML = '<h3 style="margin-bottom: 16px; color: #1F2937; font-size: 18px; font-weight: 600;">Current Tasks</h3>';
        
        if (tasks.length === 0) {
            taskContainer.innerHTML += '<p style="color: #6B7280; font-style: italic; padding: 20px; text-align: center;">No tasks yet. Create your first task above!</p>';
        } else {
            tasks.forEach(task => {
                const taskElement = createTaskElement(task);
                taskContainer.appendChild(taskElement);
            });
        }
        
        // Replace the JSON response with our visual representation
        const responseContainer = responseElement.closest('.response-col_description');
        if (responseContainer) {
            // Hide the raw JSON
            responseElement.style.display = 'none';
            
            // Add our visual representation
            const existingContainer = responseContainer.querySelector('.task-list-container');
            if (existingContainer) {
                existingContainer.replaceWith(taskContainer);
            } else {
                responseContainer.appendChild(taskContainer);
            }
        }
    }
    
    // Create individual task element matching screenshot design
    function createTaskElement(task) {
        const taskDiv = document.createElement('div');
        taskDiv.className = 'task-item';
        taskDiv.setAttribute('data-task-id', task.id);
        
        taskDiv.innerHTML = `
            <div class="task-checkbox ${task.isCompleted ? 'completed' : ''}" 
                 onclick="TaskMaster.toggleTask(${task.id}, ${!task.isCompleted})"
                 role="checkbox" 
                 aria-checked="${task.isCompleted}"
                 tabindex="0">
            </div>
            <div class="task-content">
                <div class="task-title ${task.isCompleted ? 'completed' : ''}">${escapeHtml(task.title)}</div>
                <div class="task-description ${task.isCompleted ? 'completed' : ''}">${escapeHtml(task.description || '')}</div>
                <div class="task-timestamp">Created: ${formatTimestamp(task.createdAt)}</div>
            </div>
            <button class="task-delete" onclick="TaskMaster.deleteTask(${task.id})">Delete</button>
        `;
        
        return taskDiv;
    }
    
    // Toggle task completion status
    window.TaskMaster = {
        toggleTask: async function(taskId, isCompleted) {
            console.log(`Toggling task ${taskId} to ${isCompleted ? 'completed' : 'incomplete'}`);
            
            try {
                const response = await fetch(`/api/tasks/${taskId}`, {
                    method: 'PATCH',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify({ isCompleted: isCompleted })
                });
                
                if (response.ok) {
                    // Update the visual state immediately
                    const taskElement = document.querySelector(`[data-task-id="${taskId}"]`);
                    if (taskElement) {
                        const checkbox = taskElement.querySelector('.task-checkbox');
                        const title = taskElement.querySelector('.task-title');
                        const description = taskElement.querySelector('.task-description');
                        
                        if (isCompleted) {
                            checkbox.classList.add('completed');
                            title.classList.add('completed');
                            description.classList.add('completed');
                        } else {
                            checkbox.classList.remove('completed');
                            title.classList.remove('completed');
                            description.classList.remove('completed');
                        }
                        
                        checkbox.setAttribute('aria-checked', isCompleted);
                    }
                    
                    // Refresh the task list
                    setTimeout(refreshTaskList, 500);
                } else {
                    console.error('Failed to update task');
                    alert('Failed to update task. Please try again.');
                }
            } catch (error) {
                console.error('Error toggling task:', error);
                alert('Error updating task. Please check your connection.');
            }
        },
        
        deleteTask: async function(taskId) {
            if (!confirm('Are you sure you want to delete this task?')) {
                return;
            }
            
            console.log(`Deleting task ${taskId}`);
            
            try {
                const response = await fetch(`/api/tasks/${taskId}`, {
                    method: 'DELETE'
                });
                
                if (response.ok) {
                    // Remove the task element immediately
                    const taskElement = document.querySelector(`[data-task-id="${taskId}"]`);
                    if (taskElement) {
                        taskElement.style.animation = 'fadeOut 0.3s ease-out';
                        setTimeout(() => {
                            taskElement.remove();
                            
                            // Check if task list is empty
                            const remainingTasks = document.querySelectorAll('.task-item');
                            if (remainingTasks.length === 0) {
                                const container = document.querySelector('.task-list-container');
                                if (container) {
                                    container.innerHTML = '<h3 style="margin-bottom: 16px; color: #1F2937; font-size: 18px; font-weight: 600;">Current Tasks</h3><p style="color: #6B7280; font-style: italic; padding: 20px; text-align: center;">No tasks yet. Create your first task above!</p>';
                                }
                            }
                        }, 300);
                    }
                    
                    // Refresh the task list
                    setTimeout(refreshTaskList, 800);
                } else {
                    console.error('Failed to delete task');
                    alert('Failed to delete task. Please try again.');
                }
            } catch (error) {
                console.error('Error deleting task:', error);
                alert('Error deleting task. Please check your connection.');
            }
        }
    };
    
    // Refresh task list by re-executing GET endpoint
    function refreshTaskList() {
        const getEndpoint = document.querySelector('[data-path="/api/tasks"][data-method="get"]');
        if (getEndpoint) {
            const executeButton = getEndpoint.querySelector('.btn.execute');
            if (executeButton && executeButton.textContent === 'Execute') {
                console.log('Refreshing task list...');
                executeButton.click();
            }
        }
    }
    
    // Add keyboard shortcuts
    function addKeyboardShortcuts() {
        document.addEventListener('keydown', function(e) {
            // Ctrl/Cmd + Enter to execute active form
            if ((e.ctrlKey || e.metaKey) && e.key === 'Enter') {
                const executeButton = document.querySelector('.opblock.is-open .btn.execute');
                if (executeButton) {
                    e.preventDefault();
                    executeButton.click();
                }
            }
            
            // Escape to clear focused form
            if (e.key === 'Escape') {
                const activeInput = document.activeElement;
                if (activeInput && (activeInput.tagName === 'INPUT' || activeInput.tagName === 'TEXTAREA')) {
                    activeInput.blur();
                }
            }
        });
        
        // Add keyboard support for checkboxes
        document.addEventListener('keydown', function(e) {
            if (e.target.classList.contains('task-checkbox') && (e.key === 'Enter' || e.key === ' ')) {
                e.preventDefault();
                e.target.click();
            }
        });
    }
    
    // Utility functions
    function formatTimestamp(dateString) {
        const date = new Date(dateString);
        const now = new Date();
        const diffMs = now - date;
        const diffMins = Math.floor(diffMs / 60000);
        
        if (diffMins < 1) return 'Just now';
        if (diffMins < 60) return `${diffMins} minute${diffMins === 1 ? '' : 's'} ago`;
        
        const diffHours = Math.floor(diffMins / 60);
        if (diffHours < 24) return `${diffHours} hour${diffHours === 1 ? '' : 's'} ago`;
        
        const diffDays = Math.floor(diffHours / 24);
        if (diffDays < 7) return `${diffDays} day${diffDays === 1 ? '' : 's'} ago`;
        
        return date.toLocaleDateString();
    }
    
    function escapeHtml(text) {
        if (!text) return '';
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }
    
    // Add CSS for animations
    const style = document.createElement('style');
    style.textContent = `
        @keyframes fadeOut {
            from { opacity: 1; transform: translateX(0); }
            to { opacity: 0; transform: translateX(-10px); }
        }
        
        .task-item {
            animation: fadeIn 0.3s ease-out;
        }
        
        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(-10px); }
            to { opacity: 1; transform: translateY(0); }
        }
    `;
    document.head.appendChild(style);
    
    // Initialize when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initializeTaskMaster);
    } else {
        initializeTaskMaster();
    }
    
    // Also initialize when Swagger UI loads (it loads dynamically)
    setTimeout(initializeTaskMaster, 1000);
    setTimeout(initializeTaskMaster, 3000);
    
    console.log('TaskMaster UI enhancement script loaded');
    
})();