import { useState } from 'react';

function TaskForm({ onTaskCreated }) {
  const [taskName, setTaskName] = useState('');
  const [dueDate, setDueDate] = useState('');

  const handleSubmit = (e) => {
    e.preventDefault();
    if (taskName.trim() && dueDate) {
      onTaskCreated({
        name: taskName,
        dueDate: dueDate,
        status: 'Đang làm'
      });
      setTaskName('');
      setDueDate('');
    }
  };

  return (
    <form onSubmit={handleSubmit} className="task-form">
      <h2>Thêm Task Mới</h2>
      <div className="form-group">
        <input
          type="text"
          placeholder="Tên task..."
          value={taskName}
          onChange={(e) => setTaskName(e.target.value)}
          required
        />
      </div>
      <div className="form-group">
        <input
          type="date"
          value={dueDate}
          onChange={(e) => setDueDate(e.target.value)}
          required
        />
      </div>
      <button type="submit" className="btn-primary">Thêm Task</button>
    </form>
  );
}

export default TaskForm;