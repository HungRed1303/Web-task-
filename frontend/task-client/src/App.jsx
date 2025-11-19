import { useState, useEffect } from 'react';
import TaskForm from './components/TaskForm';
import TaskList from './components/TaskList';
import { taskService } from './services/taskService';
import './App.css';

function App() {
  const [tasks, setTasks] = useState([]);
  const [filter, setFilter] = useState('all');
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    loadTasks();
  }, [filter]);

  const loadTasks = async () => {
    try {
      setLoading(true);
      let data;
      if (filter === 'all') {
        data = await taskService.getAllTasks();
      } else {
        data = await taskService.getTasksByStatus(filter);
      }
      setTasks(data);
    } catch (error) {
      console.error('Lỗi khi tải tasks:', error);
      alert('Không thể tải danh sách tasks');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTask = async (task) => {
    try {
      await taskService.createTask(task);
      loadTasks();
    } catch (error) {
      console.error('Lỗi khi tạo task:', error);
      alert('Không thể tạo task');
    }
  };

  const handleUpdateTask = async (id, updatedTask) => {
    try {
      await taskService.updateTask(id, updatedTask);
      loadTasks();
    } catch (error) {
      console.error('Lỗi khi cập nhật task:', error);
      alert('Không thể cập nhật task');
    }
  };

  const handleDeleteTask = async (id) => {
    if (window.confirm('Bạn có chắc muốn xóa task này?')) {
      try {
        await taskService.deleteTask(id);
        loadTasks();
      } catch (error) {
        console.error('Lỗi khi xóa task:', error);
        alert('Không thể xóa task');
      }
    }
  };

  return (
    <div className="App">
      <header>
        <h1>📝 Quản Lý Task Cá Nhân </h1>
      </header>

      <div className="container">
        <TaskForm onTaskCreated={handleCreateTask} />

        <div className="filter-section">
          <h2>Danh Sách Tasks</h2>
          <div className="filter-buttons">
            <button
              className={filter === 'all' ? 'active' : ''}
              onClick={() => setFilter('all')}
            >
              Tất cả
            </button>
            <button
              className={filter === 'Đang làm' ? 'active' : ''}
              onClick={() => setFilter('Đang làm')}
            >
              Đang làm
            </button>
            <button
              className={filter === 'Hoàn thành' ? 'active' : ''}
              onClick={() => setFilter('Hoàn thành')}
            >
              Hoàn thành
            </button>
          </div>
        </div>

        {loading ? (
          <p>Đang tải...</p>
        ) : (
          <TaskList
            tasks={tasks}
            onUpdate={handleUpdateTask}
            onDelete={handleDeleteTask}
          />
        )}
      </div>
    </div>
  );
}

export default App;