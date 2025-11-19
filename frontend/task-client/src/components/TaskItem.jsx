import { useState } from 'react';

function TaskItem({ task, onUpdate, onDelete }) {
  const [isEditing, setIsEditing] = useState(false);
  const [editName, setEditName] = useState(task.name);
  const [editDueDate, setEditDueDate] = useState(task.dueDate.split('T')[0]);

  const handleUpdate = () => {
    onUpdate(task.id, {
      ...task,
      name: editName,
      dueDate: editDueDate
    });
    setIsEditing(false);
  };

  const toggleStatus = () => {
    const newStatus = task.status === 'Đang làm' ? 'Hoàn thành' : 'Đang làm';
    onUpdate(task.id, { ...task, status: newStatus });
  };

  const formatDate = (dateString) => {
    const date = new Date(dateString);
    return date.toLocaleDateString('vi-VN');
  };

  return (
    <div className={`task-item ${task.status === 'Hoàn thành' ? 'completed' : ''}`}>
      {isEditing ? (
        <div className="edit-mode">
          <input
            type="text"
            value={editName}
            onChange={(e) => setEditName(e.target.value)}
          />
          <input
            type="date"
            value={editDueDate}
            onChange={(e) => setEditDueDate(e.target.value)}
          />
          <button onClick={handleUpdate} className="btn-save">Lưu</button>
          <button onClick={() => setIsEditing(false)} className="btn-cancel">Hủy</button>
        </div>
      ) : (
        <>
          <div className="task-info">
            <h3>{task.name}</h3>
            <p>Hạn: {formatDate(task.dueDate)}</p>
            <span className={`status ${task.status === 'Hoàn thành' ? 'done' : 'pending'}`}>
              {task.status}
            </span>
          </div>
          <div className="task-actions">
            <button onClick={toggleStatus} className="btn-toggle">
              {task.status === 'Đang làm' ? '✓ Hoàn thành' : '↻ Đang làm'}
            </button>
            <button onClick={() => setIsEditing(true)} className="btn-edit">Sửa</button>
            <button onClick={() => onDelete(task.id)} className="btn-delete">Xóa</button>
          </div>
        </>
      )}
    </div>
  );
}

export default TaskItem;