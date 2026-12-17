type MessageModalProps = {
  message: string
  title?: string
  isSuccess?: boolean
  onClose: () => void
}

export const MessageModal = ({
  message,
  title = 'Message',
  isSuccess,
  onClose,
}: MessageModalProps) => {
  return (
    <div
      className="fixed inset-0 z-50 flex text-center items-center justify-center bg-black/50 p-4"
      role="dialog"
      aria-modal="true"
      aria-labelledby="message-modal-title"
    >
      <div className="w-full max-w-sm rounded-lg bg-white p-6 shadow-xl dark:bg-slate-800">
        <h2
          id="message-modal-title"
          className={`text-lg font-semibold
            ${isSuccess ? " text-green-600 " : " text-red-600 dark:text-red-400 "}
            `}
        >
          {title}
          {isSuccess !== undefined && ` - ${isSuccess ? 'Success' : 'Failed'}`}
        </h2>
        <p className="mt-3 text-sm text-slate-700 dark:text-slate-300">
          {message}
        </p>
        <button
          type="button"
          onClick={onClose}
          className="mt-5 rounded-lg bg-green-600 px-4 py-2 text-sm font-semibold text-white hover:bg-green-700"
        >
          OK
        </button>
      </div>
    </div>
  )
}
