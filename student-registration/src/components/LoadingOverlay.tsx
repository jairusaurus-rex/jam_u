import { useEffect, useId, useRef } from 'react'
import { createPortal } from 'react-dom'
import { faSpinner } from '@fortawesome/free-solid-svg-icons'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'

interface LoadingOverlayProps {
  isLoading: boolean
  message?: string
}

export const LoadingOverlay = ({
  isLoading,
  message = 'Loading...',
}: LoadingOverlayProps) => {
  const dialogRef = useRef<HTMLDialogElement>(null)
  const messageId = useId()

  useEffect(() => {
    const dialog = dialogRef.current
    if (!dialog) return

    if (isLoading && !dialog.open) {
      dialog.showModal()
    } else if (!isLoading && dialog.open) {
      dialog.close()
    }

    return () => {
      if (dialog.open) dialog.close()
    }
  }, [isLoading])

  if (!isLoading) return null

  return createPortal(
    <dialog
      ref={dialogRef}
      aria-labelledby={messageId}
      onCancel={(event) => event.preventDefault()}
      className="fixed inset-0 m-0 h-dvh w-screen max-h-none max-w-none border-0 bg-transparent p-0 text-slate-900 backdrop:bg-slate-950/50 dark:text-white"
    >
      <div className="grid h-full w-full place-items-center">
        <div className="flex flex-col items-center gap-3  px-8 py-6">
          <FontAwesomeIcon
            icon={faSpinner}
            aria-hidden="true"
            className="animate-spin text-5xl text-green-700 dark:text-green-400"
          />
          <p id={messageId} role="status" aria-live="polite">
            {message}
          </p>
        </div>
      </div>
    </dialog>,
    document.body,
  )
}
